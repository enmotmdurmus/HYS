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

    [TestMethod]
    public async Task BrandsRequireAnActiveCategoryAndModelsRequireAnActiveBrand()
    {
        await using var connection = await CreateDatabaseAsync();
        await using var db = CreateContext(connection);
        var controller = new FixedAssetDefinitionsController(db);
        var category = await controller.Create(
            new SaveFixedAssetDefinitionRequest("type", "C1", "Araç", true),
            CancellationToken.None);
        Assert.IsInstanceOfType(category.Result, typeof(CreatedAtActionResult));
        var categoryId = await db.FixedAssetDefinitions
            .Where(definition => definition.Kind == "type")
            .Select(definition => definition.Id)
            .SingleAsync();

        var invalidBrand = await controller.Create(
            new SaveFixedAssetDefinitionRequest("brand", "B0", "Marka", true),
            CancellationToken.None);
        var brand = await controller.Create(
            new SaveFixedAssetDefinitionRequest("brand", "B1", "Marka", true, null, categoryId),
            CancellationToken.None);
        Assert.IsInstanceOfType(brand.Result, typeof(CreatedAtActionResult));
        var brandId = await db.FixedAssetDefinitions
            .Where(definition => definition.Kind == "brand")
            .Select(definition => definition.Id)
            .SingleAsync();

        var invalidModel = await controller.Create(
            new SaveFixedAssetDefinitionRequest("model", "M0", "Model", true),
            CancellationToken.None);
        var model = await controller.Create(
            new SaveFixedAssetDefinitionRequest("model", "M1", "Model", true, null, null, brandId),
            CancellationToken.None);

        Assert.IsInstanceOfType(invalidBrand.Result, typeof(BadRequestObjectResult));
        Assert.IsInstanceOfType(invalidModel.Result, typeof(BadRequestObjectResult));
        Assert.IsInstanceOfType(model.Result, typeof(CreatedAtActionResult));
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
                CategoryDefinitionId INTEGER NULL,
                BrandDefinitionId INTEGER NULL,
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
