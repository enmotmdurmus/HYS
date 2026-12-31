using HYS.Controllers;
using HYS.Data;
using HYS.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace HYS.Tests;

[TestClass]
public sealed class FinanceRatesControllerTests
{
    [TestMethod]
    public async Task RatesRequireActiveCurrencyPairsAndRejectDuplicatePairsByDate()
    {
        await using var connection = new SqliteConnection("Data Source=:memory:");
        await connection.OpenAsync();
        var options = new DbContextOptionsBuilder<AppDbContext>().UseSqlite(connection).Options;
        await using var db = new AppDbContext(options);
        await db.Database.ExecuteSqlRawAsync("""
            CREATE TABLE FinanceDefinitions (
                Id INTEGER NOT NULL PRIMARY KEY,
                Kind TEXT NOT NULL,
                Code TEXT NOT NULL,
                IsActive INTEGER NOT NULL
            );
            INSERT INTO FinanceDefinitions (Id, Kind, Code, IsActive) VALUES
                (1, 'currency', 'USD', 1),
                (2, 'currency', 'TRY', 1);
            CREATE TABLE FinanceExchangeRates (
                Id INTEGER NOT NULL PRIMARY KEY AUTOINCREMENT,
                Code TEXT NOT NULL,
                Name TEXT NOT NULL,
                KAYNAKDOVIZ TEXT NOT NULL,
                HEDEFDOVIZ TEXT NOT NULL,
                RateDate TEXT NOT NULL,
                ALISKUR TEXT NOT NULL,
                SATISKUR TEXT NOT NULL,
                IsActive INTEGER NOT NULL
            );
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
        var controller = new FinanceRatesController(db);
        var request = new SaveFinanceExchangeRateRequest(
            "USD-TRY-20261231",
            "USD / TRY",
            "USD",
            "TRY",
            new DateTime(2026, 12, 31),
            32.5m,
            33m,
            true);

        var created = await controller.Create(request, CancellationToken.None);
        var duplicatePair = await controller.Create(
            request with { Code = "USD-TRY-OTHER" },
            CancellationToken.None);

        Assert.IsInstanceOfType(created.Result, typeof(CreatedAtActionResult));
        Assert.IsInstanceOfType(duplicatePair.Result, typeof(ConflictObjectResult));
        var saved = await db.FinanceExchangeRates.SingleAsync();
        Assert.AreEqual("USD", saved.SourceCurrencyCode);
        Assert.AreEqual("TRY", saved.TargetCurrencyCode);
        Assert.AreEqual(32.5m, saved.BuyRate);
        Assert.AreEqual(33m, saved.SellRate);
    }
}
