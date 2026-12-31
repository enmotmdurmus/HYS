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
public sealed class EntityAttachmentsControllerTests
{
    [TestMethod]
    public async Task UploadingAndSelectingDefaultKeepsOnlyOneDefaultAndServesContent()
    {
        await using var connection = await CreateDatabaseAsync();
        await using var db = CreateContext(connection);
        var controller = CreateController(db);
        var firstUpload = await controller.Upload("items", 1, CreateFile("spec.pdf", [1, 2, 3]), true, CancellationToken.None);
        var first = (EntityAttachmentDto)((OkObjectResult)firstUpload.Result!).Value!;
        var secondUpload = await controller.Upload("items", 1, CreateFile("photo.png", [4, 5]), false, CancellationToken.None);
        var second = (EntityAttachmentDto)((OkObjectResult)secondUpload.Result!).Value!;

        Assert.IsTrue(first.IsDefault);
        Assert.IsFalse(second.IsDefault);
        Assert.AreEqual(3, first.FileSize);
        Assert.AreEqual(2, second.FileSize);

        var selected = await controller.SetDefault("items", 1, second.Id, CancellationToken.None);
        Assert.IsInstanceOfType(selected.Result, typeof(OkObjectResult));
        var selectedInReverseOrder = await controller.SetDefault("items", 1, first.Id, CancellationToken.None);
        Assert.IsInstanceOfType(selectedInReverseOrder.Result, typeof(OkObjectResult));
        var saved = await db.EntityAttachments.AsNoTracking().ToListAsync();
        Assert.IsTrue(saved.Single(item => item.Id == first.Id).IsDefault);
        Assert.IsFalse(saved.Single(item => item.Id == second.Id).IsDefault);

        var content = await controller.GetContent("items", 1, first.Id, CancellationToken.None);
        var file = content as FileContentResult;
        Assert.IsNotNull(file);
        CollectionAssert.AreEqual(new byte[] { 1, 2, 3 }, file!.FileContents);
        Assert.AreEqual("application/pdf", file.ContentType);
    }

    [TestMethod]
    public async Task UploadRejectsUnsupportedFileTypes()
    {
        await using var connection = await CreateDatabaseAsync();
        await using var db = CreateContext(connection);
        var controller = CreateController(db);

        var result = await controller.Upload("items", 1, CreateFile("script.html", [1]), false, CancellationToken.None);

        Assert.IsInstanceOfType(result.Result, typeof(BadRequestObjectResult));
        Assert.AreEqual(0, await db.EntityAttachments.CountAsync());
    }

    [TestMethod]
    public async Task UploadRejectsDuplicateFileNamesIgnoringCase()
    {
        await using var connection = await CreateDatabaseAsync();
        await using var db = CreateContext(connection);
        var controller = CreateController(db);
        var firstUpload = await controller.Upload("items", 1, CreateFile("spec.pdf", [1, 2, 3]), false, CancellationToken.None);
        Assert.IsInstanceOfType(firstUpload.Result, typeof(OkObjectResult));

        var duplicateUpload = await controller.Upload("items", 1, CreateFile("SPEC.PDF", [4, 5, 6]), false, CancellationToken.None);

        Assert.IsInstanceOfType(duplicateUpload.Result, typeof(BadRequestObjectResult));
        Assert.AreEqual(1, await db.EntityAttachments.CountAsync());
    }

    private static EntityAttachmentsController CreateController(AppDbContext db) =>
        new(db)
        {
            ControllerContext = new ControllerContext { HttpContext = new DefaultHttpContext() },
        };

    private static FormFile CreateFile(string fileName, byte[] content)
    {
        var stream = new MemoryStream(content);
        return new FormFile(stream, 0, stream.Length, "file", fileName);
    }

    private static AppDbContext CreateContext(SqliteConnection connection) =>
        new(new DbContextOptionsBuilder<AppDbContext>().UseSqlite(connection).Options);

    private static async Task<SqliteConnection> CreateDatabaseAsync()
    {
        var connection = new SqliteConnection("Data Source=:memory:");
        await connection.OpenAsync();
        await using var db = CreateContext(connection);
        await db.Database.ExecuteSqlRawAsync("""
            CREATE TABLE Items (Id INTEGER NOT NULL PRIMARY KEY);
            INSERT INTO Items (Id) VALUES (1);
            CREATE TABLE EntityAttachments (
                Id INTEGER NOT NULL PRIMARY KEY AUTOINCREMENT,
                OwnerType TEXT NOT NULL,
                OwnerId INTEGER NOT NULL,
                FileName TEXT NOT NULL,
                ContentType TEXT NOT NULL,
                Content BLOB NOT NULL,
                IsDefault INTEGER NOT NULL,
                CreatedAtUtc TEXT NOT NULL
            );
            CREATE UNIQUE INDEX IX_EntityAttachments_OwnerType_OwnerId_IsDefault
                ON EntityAttachments(OwnerType, OwnerId, IsDefault) WHERE IsDefault = 1;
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
