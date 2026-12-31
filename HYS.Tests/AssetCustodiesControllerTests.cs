using HYS.Controllers;
using HYS.Data;
using HYS.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace HYS.Tests;

[TestClass]
public sealed class AssetCustodiesControllerTests
{
    [TestMethod]
    public async Task AssignUsesPersonnelAndTransferKeepsBothCustodyRecords()
    {
        await using var connection = await CreateDatabaseAsync();
        await using var db = CreateContext(connection);
        await SeedAsync(db, personCount: 2, assetCount: 1);
        var controller = new AssetCustodiesController(db);

        var assigned = await controller.Assign(
            new AssignAssetRequest { AssetId = 1, PersonnelId = 1 },
            CancellationToken.None);
        Assert.IsInstanceOfType(assigned, typeof(ObjectResult));
        Assert.AreEqual(StatusCodes.Status201Created, ((ObjectResult)assigned).StatusCode);

        var initial = await db.AssetCustodies.SingleAsync();
        var transferred = await controller.Transfer(
            initial.Id,
            new TransferAssetRequest { PersonnelId = 2, AssignmentNote = "Vardiya değişimi" },
            CancellationToken.None);

        Assert.IsInstanceOfType(transferred, typeof(ObjectResult));
        Assert.AreEqual(StatusCodes.Status201Created, ((ObjectResult)transferred).StatusCode);
        var records = await db.AssetCustodies.OrderBy(record => record.Id).ToListAsync();
        Assert.AreEqual(2, records.Count);
        Assert.IsNotNull(records[0].ReturnedAt);
        Assert.AreEqual("personnel", records[0].ReturnDestinationType);
        Assert.AreEqual("Mehmet Demir", records[0].ReturnDestinationName);
        Assert.AreEqual(2, records[1].PersonnelId);
        Assert.AreEqual("Mehmet Demir", records[1].RecipientName);
        Assert.IsNull(records[1].ReturnedAt);
    }

    [TestMethod]
    public async Task ReturnCanTargetAWarehouseOrDepartment()
    {
        await using var connection = await CreateDatabaseAsync();
        await using var db = CreateContext(connection);
        await SeedAsync(db, personCount: 1, assetCount: 2, includeWarehouse: true);
        var controller = new AssetCustodiesController(db);

        await controller.Assign(new AssignAssetRequest { AssetId = 1, PersonnelId = 1 }, CancellationToken.None);
        await controller.Assign(new AssignAssetRequest { AssetId = 2, PersonnelId = 1 }, CancellationToken.None);
        var records = await db.AssetCustodies.OrderBy(record => record.AssetId).ToListAsync();

        var warehouseReturn = await controller.Return(
            records[0].Id,
            new ReturnAssetRequest { DestinationType = "warehouse", WarehouseId = 1 },
            CancellationToken.None);
        var departmentReturn = await controller.Return(
            records[1].Id,
            new ReturnAssetRequest { DestinationType = "department", Department = "Bakım Atölyesi" },
            CancellationToken.None);

        Assert.IsInstanceOfType(warehouseReturn, typeof(OkObjectResult));
        Assert.IsInstanceOfType(departmentReturn, typeof(OkObjectResult));
        var returned = await db.AssetCustodies.OrderBy(record => record.AssetId).ToListAsync();
        Assert.AreEqual("warehouse", returned[0].ReturnDestinationType);
        Assert.AreEqual(1, returned[0].ReturnWarehouseId);
        Assert.AreEqual("Merkez Depo", returned[0].ReturnDestinationName);
        Assert.AreEqual("department", returned[1].ReturnDestinationType);
        Assert.AreEqual("Bakım Atölyesi", returned[1].ReturnDepartment);
        Assert.AreEqual("Bakım Atölyesi", returned[1].ReturnDestinationName);
    }

    [TestMethod]
    public async Task AssignRejectsInactivePersonnelAndTransferRejectsTheCurrentRecipient()
    {
        await using var connection = await CreateDatabaseAsync();
        await using var db = CreateContext(connection);
        await SeedAsync(db, personCount: 1, assetCount: 1, includeInactivePerson: true);
        var controller = new AssetCustodiesController(db);

        var inactiveAssignment = await controller.Assign(
            new AssignAssetRequest { AssetId = 1, PersonnelId = 2 },
            CancellationToken.None);
        Assert.IsInstanceOfType(inactiveAssignment, typeof(BadRequestObjectResult));

        await controller.Assign(new AssignAssetRequest { AssetId = 1, PersonnelId = 1 }, CancellationToken.None);
        var record = await db.AssetCustodies.SingleAsync();
        var samePersonTransfer = await controller.Transfer(
            record.Id,
            new TransferAssetRequest { PersonnelId = 1 },
            CancellationToken.None);
        Assert.IsInstanceOfType(samePersonTransfer, typeof(BadRequestObjectResult));
    }

    private static AppDbContext CreateContext(SqliteConnection connection) =>
        new(new DbContextOptionsBuilder<AppDbContext>().UseSqlite(connection).Options);

    private static async Task<SqliteConnection> CreateDatabaseAsync()
    {
        var connection = new SqliteConnection("Data Source=:memory:");
        await connection.OpenAsync();
        await using var db = CreateContext(connection);
        await db.Database.ExecuteSqlRawAsync("""
            CREATE TABLE Personnel (Id INTEGER NOT NULL PRIMARY KEY, Name TEXT NOT NULL, Department TEXT NULL, IsActive INTEGER NOT NULL);
            CREATE TABLE FixedAssets (ID INTEGER NOT NULL PRIMARY KEY, KODU TEXT NOT NULL, TANIMI TEXT NOT NULL, IsActive INTEGER NOT NULL);
            CREATE TABLE Warehouses (Id INTEGER NOT NULL PRIMARY KEY, Code TEXT NOT NULL, Name TEXT NOT NULL, IsActive INTEGER NOT NULL, IsDefault INTEGER NOT NULL);
            CREATE TABLE AuditLogs (
                Id INTEGER NOT NULL PRIMARY KEY AUTOINCREMENT,
                EntityName TEXT NOT NULL,
                EntityId TEXT NOT NULL,
                Action TEXT NOT NULL,
                ChangedAtUtc TEXT NOT NULL,
                ChangedByUserId INTEGER NULL,
                ChangedByUserName TEXT NOT NULL,
                ChangedFieldsJson TEXT NOT NULL,
                OldValuesJson TEXT NULL,
                NewValuesJson TEXT NULL
            );
            CREATE TABLE AssetCustodies (
                Id INTEGER NOT NULL PRIMARY KEY AUTOINCREMENT,
                AssetId INTEGER NOT NULL,
                PersonnelId INTEGER NULL,
                RecipientName TEXT NOT NULL,
                Department TEXT NULL,
                AssignedAt TEXT NOT NULL,
                ReturnedAt TEXT NULL,
                AssignmentNote TEXT NULL,
                ReturnNote TEXT NULL,
                ReturnDestinationType TEXT NULL,
                ReturnDestinationName TEXT NULL,
                ReturnWarehouseId INTEGER NULL,
                ReturnDepartment TEXT NULL,
                FOREIGN KEY (AssetId) REFERENCES FixedAssets (ID),
                FOREIGN KEY (PersonnelId) REFERENCES Personnel (Id),
                FOREIGN KEY (ReturnWarehouseId) REFERENCES Warehouses (Id)
            );
            CREATE UNIQUE INDEX IX_AssetCustodies_AssetId
                ON AssetCustodies(AssetId) WHERE ReturnedAt IS NULL;
            """);
        return connection;
    }

    private static async Task SeedAsync(
        AppDbContext db,
        int personCount,
        int assetCount,
        bool includeWarehouse = false,
        bool includeInactivePerson = false)
    {
        await db.Database.ExecuteSqlRawAsync(
            "INSERT INTO Personnel (Id, Name, Department, IsActive) VALUES (1, 'Ayşe Yılmaz', 'Bakım', 1);");
        if (personCount > 1)
            await db.Database.ExecuteSqlRawAsync(
                "INSERT INTO Personnel (Id, Name, Department, IsActive) VALUES (2, 'Mehmet Demir', 'Üretim', 1);");
        if (includeInactivePerson)
            await db.Database.ExecuteSqlRawAsync(
                "INSERT INTO Personnel (Id, Name, Department, IsActive) VALUES (2, 'Pasif Personel', 'Bakım', 0);");
        for (var id = 1; id <= assetCount; id++)
            await db.Database.ExecuteSqlRawAsync(
                "INSERT INTO FixedAssets (ID, KODU, TANIMI, IsActive) VALUES ({0}, {1}, {2}, 1);",
                id,
                $"V-{id}",
                $"Varlık {id}");
        if (includeWarehouse)
            await db.Database.ExecuteSqlRawAsync(
                "INSERT INTO Warehouses (Id, Code, Name, IsActive, IsDefault) VALUES (1, 'D-1', 'Merkez Depo', 1, 1);");
    }
}
