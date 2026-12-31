using HYS.Data;
using HYS.Models;
using HYS.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;

namespace HYS.Controllers;

[ApiController]
[Route("api/finance-rates")]
public sealed class FinanceRatesController(AppDbContext db) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IEnumerable<FinanceExchangeRate>>> GetAll(CancellationToken cancellationToken) =>
        Ok(await db.FinanceExchangeRates
            .AsNoTracking()
            .OrderByDescending(rate => rate.RateDate)
            .ThenBy(rate => rate.SourceCurrencyCode)
            .ThenBy(rate => rate.TargetCurrencyCode)
            .ToListAsync(cancellationToken));

    [HttpPost]
    public async Task<ActionResult<FinanceExchangeRate>> Create(
        [FromBody] SaveFinanceExchangeRateRequest request,
        CancellationToken cancellationToken)
    {
        var (sourceCurrencyCode, targetCurrencyCode, rateDate, error) = await ValidateAsync(request, cancellationToken);
        if (error is not null) return BadRequest(error);
        if (await db.FinanceExchangeRates.AnyAsync(rate => rate.Code == request.Code!.Trim(), cancellationToken))
            return Conflict("Bu kur kodu zaten kullanılıyor.");
        if (await db.FinanceExchangeRates.AnyAsync(
                rate => rate.SourceCurrencyCode == sourceCurrencyCode &&
                    rate.TargetCurrencyCode == targetCurrencyCode &&
                    rate.RateDate == rateDate,
                cancellationToken))
            return Conflict("Bu döviz çifti için bu tarihte kur zaten tanımlı.");

        var rate = new FinanceExchangeRate
        {
            Code = request.Code!.Trim(),
            Name = request.Name!.Trim(),
            SourceCurrencyCode = sourceCurrencyCode!,
            TargetCurrencyCode = targetCurrencyCode!,
            RateDate = rateDate,
            BuyRate = request.BuyRate,
            SellRate = request.SellRate,
            IsActive = request.IsActive,
        };
        db.FinanceExchangeRates.Add(rate);
        await db.SaveChangesAsync(cancellationToken);
        return CreatedAtAction(nameof(GetAll), new { id = rate.Id }, rate);
    }

    [HttpPut("{id:int}")]
    public async Task<ActionResult<FinanceExchangeRate>> Update(
        int id,
        [FromBody] SaveFinanceExchangeRateRequest request,
        CancellationToken cancellationToken)
    {
        var rate = await db.FinanceExchangeRates.FindAsync([id], cancellationToken);
        if (rate is null) return NotFound("Döviz kuru bulunamadı.");

        var (sourceCurrencyCode, targetCurrencyCode, rateDate, error) = await ValidateAsync(request, cancellationToken);
        if (error is not null) return BadRequest(error);
        if (await db.FinanceExchangeRates.AnyAsync(
                item => item.Code == request.Code!.Trim() && item.Id != id,
                cancellationToken))
            return Conflict("Bu kur kodu zaten kullanılıyor.");
        if (await db.FinanceExchangeRates.AnyAsync(
                item => item.SourceCurrencyCode == sourceCurrencyCode &&
                    item.TargetCurrencyCode == targetCurrencyCode &&
                    item.RateDate == rateDate &&
                    item.Id != id,
                cancellationToken))
            return Conflict("Bu döviz çifti için bu tarihte kur zaten tanımlı.");

        rate.Code = request.Code!.Trim();
        rate.Name = request.Name!.Trim();
        rate.SourceCurrencyCode = sourceCurrencyCode!;
        rate.TargetCurrencyCode = targetCurrencyCode!;
        rate.RateDate = rateDate;
        rate.BuyRate = request.BuyRate;
        rate.SellRate = request.SellRate;
        rate.IsActive = request.IsActive;
        await db.SaveChangesAsync(cancellationToken);
        return Ok(rate);
    }

    private async Task<(string? SourceCurrencyCode, string? TargetCurrencyCode, DateTime RateDate, string? Error)> ValidateAsync(
        SaveFinanceExchangeRateRequest request,
        CancellationToken cancellationToken)
    {
        var code = request.Code?.Trim();
        var name = request.Name?.Trim();
        var sourceCurrencyCode = request.SourceCurrencyCode?.Trim().ToUpperInvariant();
        var targetCurrencyCode = request.TargetCurrencyCode?.Trim().ToUpperInvariant();
        if (string.IsNullOrWhiteSpace(code)) return (null, null, default, "Kur kodu zorunludur.");
        if (code.Length > 40) return (null, null, default, "Kur kodu en fazla 40 karakter olabilir.");
        if (string.IsNullOrWhiteSpace(name)) return (null, null, default, "Kur tanımı zorunludur.");
        if (name.Length > 150) return (null, null, default, "Kur tanımı en fazla 150 karakter olabilir.");
        if (string.IsNullOrWhiteSpace(sourceCurrencyCode) || sourceCurrencyCode.Length > 3)
            return (null, null, default, "Geçerli kaynak döviz seçilmelidir.");
        if (string.IsNullOrWhiteSpace(targetCurrencyCode) || targetCurrencyCode.Length > 3)
            return (null, null, default, "Geçerli hedef döviz seçilmelidir.");
        if (request.BuyRate <= 0 || request.SellRate <= 0)
            return (null, null, default, "Alış ve satış kuru sıfırdan büyük olmalıdır.");
        if (request.RateDate == default)
            return (null, null, default, "Kur tarihi zorunludur.");
        var currencyCodes = await db.FinanceDefinitions
            .Where(definition => definition.Kind == FinanceDefinitionKinds.Currency &&
                definition.IsActive &&
                (definition.Code == sourceCurrencyCode || definition.Code == targetCurrencyCode))
            .Select(definition => definition.Code)
            .ToListAsync(cancellationToken);
        if (!currencyCodes.Contains(sourceCurrencyCode, StringComparer.OrdinalIgnoreCase) ||
            !currencyCodes.Contains(targetCurrencyCode, StringComparer.OrdinalIgnoreCase))
            return (null, null, default, "Kaynak ve hedef döviz etkin döviz tanımlarından seçilmelidir.");

        return (sourceCurrencyCode, targetCurrencyCode, request.RateDate.Date, null);
    }
}

public sealed record SaveFinanceExchangeRateRequest(
    [property: Required, StringLength(40)] string? Code,
    [property: Required, StringLength(150)] string? Name,
    [property: Required, StringLength(3, MinimumLength = 1)] string? SourceCurrencyCode,
    [property: Required, StringLength(3, MinimumLength = 1)] string? TargetCurrencyCode,
    DateTime RateDate,
    decimal BuyRate,
    decimal SellRate,
    bool IsActive);
