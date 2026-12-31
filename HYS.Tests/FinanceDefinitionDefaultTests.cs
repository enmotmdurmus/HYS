using HYS.Controllers;
using HYS.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace HYS.Tests;

[TestClass]
public sealed class FinanceDefinitionDefaultTests
{
    [TestMethod]
    public async Task BankAndCardDefinitionsSaveResponsiblePersonnelAndCardAmounts()
    {
        await using var connection = new SqliteConnection("Data Source=:memory:");
        await connection.OpenAsync();
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseSqlite(connection)
            .Options;

        await using var db = new AppDbContext(options);
        await CreateSchemaAsync(db);
        await db.Database.ExecuteSqlRawAsync(
            "INSERT INTO Personnel (Id, Name, IsActive) VALUES (1, 'Ayşe Yılmaz', 1)");
        var controller = new FinanceDefinitionsController(db);

        var bank = await controller.Create(
            new SaveFinanceDefinitionRequest("bank", "BNK01", "Örnek Banka", null, null, null, true, false, 1),
            CancellationToken.None);
        var card = await controller.Create(
            new SaveFinanceDefinitionRequest("card", "CARD01", "Örnek Kart", null, null, null, true, false, 1, 1500m, 250m, 1250m),
            CancellationToken.None);

        var bankDto = (FinanceDefinitionDto)((CreatedAtActionResult)bank.Result!).Value!;
        var cardDto = (FinanceDefinitionDto)((CreatedAtActionResult)card.Result!).Value!;
        Assert.AreEqual("Ayşe Yılmaz", bankDto.ResponsiblePersonnelName);
        Assert.AreEqual(1500m, cardDto.Income);
        Assert.AreEqual(250m, cardDto.Expense);
        Assert.AreEqual(1250m, cardDto.Balance);
        Assert.AreEqual("Ayşe Yılmaz", cardDto.ResponsiblePersonnelName);
    }

    [TestMethod]
    public async Task SettingStatusDefaultReplacesPreviousDefault()
    {
        await using var connection = new SqliteConnection("Data Source=:memory:");
        await connection.OpenAsync();
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseSqlite(connection)
            .Options;

        await using var db = new AppDbContext(options);
        await CreateSchemaAsync(db);
        var controller = new FinanceDefinitionsController(db);

        var first = await controller.Create(
            new SaveFinanceDefinitionRequest("status", "OPEN", "Açık", null, null, null, true, true),
            CancellationToken.None);
        Assert.IsInstanceOfType(first.Result, typeof(CreatedAtActionResult));
        var firstDefinition = (FinanceDefinitionDto)((CreatedAtActionResult)first.Result!).Value!;

        var second = await controller.Create(
            new SaveFinanceDefinitionRequest("status", "CLOSED", "Kapalı", null, null, null, true, true),
            CancellationToken.None);
        Assert.IsInstanceOfType(second.Result, typeof(CreatedAtActionResult));

        db.ChangeTracker.Clear();
        var updated = await controller.Update(
            firstDefinition.Id,
            new SaveFinanceDefinitionRequest("status", "OPEN", "Açık", null, null, null, true, true),
            CancellationToken.None);
        Assert.IsInstanceOfType(updated.Result, typeof(OkObjectResult));

        var definitions = await db.FinanceDefinitions
            .AsNoTracking()
            .OrderBy(definition => definition.Code)
            .ToListAsync();
        Assert.IsTrue(definitions.Single(definition => definition.Code == "OPEN").IsDefault);
        Assert.IsFalse(definitions.Single(definition => definition.Code == "CLOSED").IsDefault);
    }

    [TestMethod]
    public async Task SetDefaultEndpointReplacesPreviousDefault()
    {
        await using var connection = new SqliteConnection("Data Source=:memory:");
        await connection.OpenAsync();
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseSqlite(connection)
            .Options;

        await using var db = new AppDbContext(options);
        await CreateSchemaAsync(db);
        var controller = new FinanceDefinitionsController(db);

        var first = await controller.Create(
            new SaveFinanceDefinitionRequest("status", "OPEN", "Açık", null, null, null, true, false),
            CancellationToken.None);
        var firstDefinition = (FinanceDefinitionDto)((CreatedAtActionResult)first.Result!).Value!;

        var second = await controller.Create(
            new SaveFinanceDefinitionRequest("status", "CLOSED", "Kapalı", null, null, null, true, true),
            CancellationToken.None);
        Assert.IsInstanceOfType(second.Result, typeof(CreatedAtActionResult));

        db.ChangeTracker.Clear();
        var updated = await controller.SetDefault(
            firstDefinition.Id,
            new SetFinanceDefinitionDefaultRequest(true),
            CancellationToken.None);
        Assert.IsInstanceOfType(updated.Result, typeof(OkObjectResult));

        var definitions = await db.FinanceDefinitions.AsNoTracking().ToListAsync();
        Assert.IsTrue(definitions.Single(definition => definition.Id == firstDefinition.Id).IsDefault);
        Assert.IsFalse(definitions.Single(definition => definition.Code == "CLOSED").IsDefault);
    }

    [TestMethod]
    public async Task OnlyStatusDefinitionsCanBeMarkedDefault()
    {
        await using var connection = new SqliteConnection("Data Source=:memory:");
        await connection.OpenAsync();
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseSqlite(connection)
            .Options;

        await using var db = new AppDbContext(options);
        await CreateSchemaAsync(db);
        var controller = new FinanceDefinitionsController(db);

        var result = await controller.Create(
            new SaveFinanceDefinitionRequest("cash", "CASH", "Kasa", null, null, null, true, true),
            CancellationToken.None);

        Assert.IsInstanceOfType(result.Result, typeof(BadRequestObjectResult));
        Assert.AreEqual(0, await db.FinanceDefinitions.CountAsync());
    }

    private static Task<int> CreateSchemaAsync(AppDbContext db) =>
        db.Database.ExecuteSqlRawAsync("""
            CREATE TABLE Personnel (
                Id INTEGER NOT NULL PRIMARY KEY,
                Name TEXT NOT NULL,
                IsActive INTEGER NOT NULL
            );
            CREATE TABLE FinanceDefinitions (
                Id INTEGER NOT NULL PRIMARY KEY AUTOINCREMENT,
                Kind TEXT NOT NULL,
                Code TEXT NOT NULL,
                Name TEXT NOT NULL,
                CurrencyCode TEXT NULL,
                WarehouseId INTEGER NULL,
                ResponsiblePersonnelId INTEGER NULL,
                Income TEXT NULL,
                Expense TEXT NULL,
                Balance TEXT NULL,
                InventoryDirection INTEGER NULL,
                IsActive INTEGER NOT NULL,
                IsDefault INTEGER NOT NULL,
                CreatedAtUtc TEXT NOT NULL
            );
            CREATE UNIQUE INDEX IX_FinanceDefinitions_Kind_Code ON FinanceDefinitions(Kind, Code);
            CREATE UNIQUE INDEX IX_FinanceDefinitions_Kind ON FinanceDefinitions(Kind)
                WHERE Kind = 'status' AND IsDefault = 1;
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
            """);
}
