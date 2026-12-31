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
        var project = await controller.Create(
            new SaveFixedAssetDefinitionRequest("project", "P1", "Kampüs", true),
            CancellationToken.None);

        Assert.IsInstanceOfType(created.Result, typeof(CreatedAtActionResult));
        Assert.IsInstanceOfType(duplicate.Result, typeof(ConflictObjectResult));
        Assert.IsInstanceOfType(sameCodeInAnotherList.Result, typeof(CreatedAtActionResult));
        Assert.IsInstanceOfType(project.Result, typeof(CreatedAtActionResult));
        Assert.AreEqual(3, await db.FixedAssetDefinitions.CountAsync());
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

    [TestMethod]
    public async Task SectionDefinitionsCanBeLinkedToActiveProjects()
    {
        await using var connection = await CreateDatabaseAsync();
        await using var db = CreateContext(connection);
        var controller = new FixedAssetDefinitionsController(db);
        await controller.Create(
            new SaveFixedAssetDefinitionRequest("project", "P1", "Kampüs", true),
            CancellationToken.None);
        var projectId = await db.FixedAssetDefinitions
            .Where(definition => definition.Kind == "project")
            .Select(definition => definition.Id)
            .SingleAsync();

        var result = await controller.Create(
            new SaveFixedAssetDefinitionRequest("section", "S1", "İdari Blok", true, projectId),
            CancellationToken.None);

        Assert.IsInstanceOfType(result.Result, typeof(CreatedAtActionResult));
        var section = await db.FixedAssetDefinitions.SingleAsync(definition => definition.Kind == "section");
        Assert.AreEqual(projectId, section.ProjectId);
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
                ProjectId INTEGER NULL,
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
