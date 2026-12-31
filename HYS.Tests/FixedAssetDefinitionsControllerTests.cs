using HYS.Controllers;
using HYS.Data;
using HYS.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace HYS.Tests;

[TestClass]
public sealed class FixedAssetDefinitionsControllerTests
{
    [TestMethod]
    public async Task DefinitionCodesAreUniqueWithinEachList()
    {
        await using var connection = await CreateDatabaseAsync();
        await using var db = CreateContext(connection);
        var controller = new FixedAssetDefinitionsController(db);

        var created = await controller.Create(
            new SaveFixedAssetDefinitionRequest("status", "K", "Kullanımda", true),
            CancellationToken.None);
        var duplicate = await controller.Create(
            new SaveFixedAssetDefinitionRequest("status", "K", "Kullanımda", true),
            CancellationToken.None);
        var sameCodeInAnotherList = await controller.Create(
            new SaveFixedAssetDefinitionRequest("type", "K", "Ekipman", true),
            CancellationToken.None);

        Assert.IsInstanceOfType(created.Result, typeof(CreatedAtActionResult));
        Assert.IsInstanceOfType(duplicate.Result, typeof(ConflictObjectResult));
        Assert.IsInstanceOfType(sameCodeInAnotherList.Result, typeof(CreatedAtActionResult));
        Assert.AreEqual(2, await db.FixedAssetDefinitions.CountAsync());
    }

    [TestMethod]
    public async Task DefinitionKindCannotBeChangedAfterCreation()
    {
        await using var connection = await CreateDatabaseAsync();
        await using var db = CreateContext(connection);
        var definition = new FixedAssetDefinition { Kind = "status", Code = "K", Name = "Kullanımda" };
        db.FixedAssetDefinitions.Add(definition);
        await db.SaveChangesAsync();
        var controller = new FixedAssetDefinitionsController(db);

        var result = await controller.Update(
            definition.Id,
            new SaveFixedAssetDefinitionRequest("type", "K", "Ekipman", true),
            CancellationToken.None);

        Assert.IsInstanceOfType(result.Result, typeof(BadRequestObjectResult));
        Assert.AreEqual("status", (await db.FixedAssetDefinitions.SingleAsync()).Kind);
    }

    private static AppDbContext CreateContext(SqliteConnection connection) =>
        new(new DbContextOptionsBuilder<AppDbContext>().UseSqlite(connection).Options);

    private static async Task<SqliteConnection> CreateDatabaseAsync()
    {
        var connection = new SqliteConnection("Data Source=:memory:");
        await connection.OpenAsync();
        await using var db = CreateContext(connection);
        await db.Database.ExecuteSqlRawAsync("""
            CREATE TABLE FixedAssetDefinitions (
                Id INTEGER NOT NULL PRIMARY KEY AUTOINCREMENT,
                Kind TEXT NOT NULL,
                Code TEXT NOT NULL,
                Name TEXT NOT NULL,
                IsActive INTEGER NOT NULL,
                CreatedAtUtc TEXT NOT NULL
            );
            CREATE UNIQUE INDEX IX_FixedAssetDefinitions_Kind_Code
                ON FixedAssetDefinitions(Kind, Code);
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
        return connection;
    }
}
