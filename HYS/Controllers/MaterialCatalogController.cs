using HYS.Data;
using HYS.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace HYS.Controllers;

[ApiController]
[Route("api/material-special-codes")]
public sealed class MaterialSpecialCodesController(AppDbContext db) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IEnumerable<MaterialSpecialCode>>> GetAll(CancellationToken cancellationToken) =>
        Ok(await db.MaterialSpecialCodes
            .AsNoTracking()
            .OrderBy(item => item.GroupCode)
            .ThenBy(item => item.Code)
            .ToListAsync(cancellationToken));

    [HttpPost]
    public async Task<ActionResult<MaterialSpecialCode>> Create(
        [FromBody] SaveMaterialSpecialCodeRequest request,
        CancellationToken cancellationToken)
    {
        var (groupCode, code, name, error) = Validate(request);
        if (error is not null) return BadRequest(error);
        if (await db.MaterialSpecialCodes.AnyAsync(
                item => item.GroupCode == groupCode && item.Code == code,
                cancellationToken))
            return Conflict("Bu kod grubunda aynı özel kod zaten tanımlı.");

        var item = new MaterialSpecialCode
        {
            GroupCode = groupCode!,
            Code = code!,
            Name = name!,
            IsActive = request.IsActive,
        };
        db.MaterialSpecialCodes.Add(item);
        await db.SaveChangesAsync(cancellationToken);
        return CreatedAtAction(nameof(GetAll), new { }, item);
    }

    [HttpPut("{id:int}")]
    public async Task<ActionResult<MaterialSpecialCode>> Update(
        int id,
        [FromBody] SaveMaterialSpecialCodeRequest request,
        CancellationToken cancellationToken)
    {
        var item = await db.MaterialSpecialCodes.FindAsync([id], cancellationToken);
        if (item is null) return NotFound("Özel kod bulunamadı.");

        var (groupCode, code, name, error) = Validate(request);
        if (error is not null) return BadRequest(error);
        if (await db.MaterialSpecialCodes.AnyAsync(
                existing => existing.Id != id &&
                    existing.GroupCode == groupCode &&
                    existing.Code == code,
                cancellationToken))
            return Conflict("Bu kod grubunda aynı özel kod zaten tanımlı.");

        item.GroupCode = groupCode!;
        item.Code = code!;
        item.Name = name!;
        item.IsActive = request.IsActive;
        await db.SaveChangesAsync(cancellationToken);
        return Ok(item);
    }

    private static (string? GroupCode, string? Code, string? Name, string? Error) Validate(
        SaveMaterialSpecialCodeRequest request)
    {
        var groupCode = request.GroupCode?.Trim();
        var code = request.Code?.Trim();
        var name = request.Name?.Trim();
        if (string.IsNullOrWhiteSpace(groupCode)) return (null, null, null, "Kod grubu zorunludur.");
        if (groupCode.Length > 40) return (null, null, null, "Kod grubu en fazla 40 karakter olabilir.");
        if (string.IsNullOrWhiteSpace(code)) return (null, null, null, "Kod zorunludur.");
        if (code.Length > 40) return (null, null, null, "Kod en fazla 40 karakter olabilir.");
        if (string.IsNullOrWhiteSpace(name)) return (null, null, null, "Tanım zorunludur.");
        if (name.Length > 150) return (null, null, null, "Tanım en fazla 150 karakter olabilir.");
        return (groupCode, code, name, null);
    }
}

public sealed record SaveMaterialSpecialCodeRequest(
    string? GroupCode,
    string? Code,
    string? Name,
    bool IsActive);

[ApiController]
[Route("api/material-units")]
public sealed class MaterialUnitsController(AppDbContext db) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IEnumerable<MaterialUnit>>> GetAll(CancellationToken cancellationToken) =>
        Ok(await db.MaterialUnits
            .AsNoTracking()
            .OrderBy(item => item.Code)
            .ToListAsync(cancellationToken));

    [HttpPost]
    public async Task<ActionResult<MaterialUnit>> Create(
        [FromBody] SaveMaterialUnitRequest request,
        CancellationToken cancellationToken)
    {
        var (code, name, symbol, decimalPlaces, error) = Validate(request);
        if (error is not null) return BadRequest(error);
        if (await db.MaterialUnits.AnyAsync(item => item.Code == code, cancellationToken))
            return Conflict("Bu birim kodu zaten kullanılıyor.");

        var unit = new MaterialUnit
        {
            Code = code!,
            Name = name!,
            Symbol = symbol,
            DecimalPlaces = decimalPlaces,
            IsActive = request.IsActive,
        };
        db.MaterialUnits.Add(unit);
        await db.SaveChangesAsync(cancellationToken);
        return CreatedAtAction(nameof(GetAll), new { }, unit);
    }

    [HttpPut("{id:int}")]
    public async Task<ActionResult<MaterialUnit>> Update(
        int id,
        [FromBody] SaveMaterialUnitRequest request,
        CancellationToken cancellationToken)
    {
        var unit = await db.MaterialUnits.FindAsync([id], cancellationToken);
        if (unit is null) return NotFound("Malzeme birimi bulunamadı.");

        var (code, name, symbol, decimalPlaces, error) = Validate(request);
        if (error is not null) return BadRequest(error);
        if (await db.MaterialUnits.AnyAsync(
                item => item.Id != id && item.Code == code,
                cancellationToken))
            return Conflict("Bu birim kodu zaten kullanılıyor.");

        unit.Code = code!;
        unit.Name = name!;
        unit.Symbol = symbol;
        unit.DecimalPlaces = decimalPlaces;
        unit.IsActive = request.IsActive;
        await db.SaveChangesAsync(cancellationToken);
        return Ok(unit);
    }

    private static (string? Code, string? Name, string? Symbol, int DecimalPlaces, string? Error) Validate(
        SaveMaterialUnitRequest request)
    {
        var code = request.Code?.Trim();
        var name = request.Name?.Trim();
        var symbol = string.IsNullOrWhiteSpace(request.Symbol) ? null : request.Symbol.Trim();
        if (string.IsNullOrWhiteSpace(code)) return (null, null, null, 0, "Birim kodu zorunludur.");
        if (code.Length > 30) return (null, null, null, 0, "Birim kodu en fazla 30 karakter olabilir.");
        if (string.IsNullOrWhiteSpace(name)) return (null, null, null, 0, "Birim adı zorunludur.");
        if (name.Length > 100) return (null, null, null, 0, "Birim adı en fazla 100 karakter olabilir.");
        if (symbol?.Length > 20) return (null, null, null, 0, "Birim sembolü en fazla 20 karakter olabilir.");
        if (request.DecimalPlaces is < 0 or > 6) return (null, null, null, 0, "Ondalık basamak sayısı 0 ile 6 arasında olmalıdır.");
        return (code, name, symbol, request.DecimalPlaces, null);
    }
}

public sealed record SaveMaterialUnitRequest(
    string? Code,
    string? Name,
    string? Symbol,
    int DecimalPlaces,
    bool IsActive);

[ApiController]
[Route("api/material-unit-prices")]
public sealed class MaterialUnitPricesController(AppDbContext db) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IEnumerable<MaterialUnitPriceDto>>> GetAll(CancellationToken cancellationToken)
    {
        var prices = await db.MaterialUnitPrices
            .AsNoTracking()
            .Include(price => price.Item)
            .Include(price => price.MaterialUnit)
            .OrderBy(price => price.Item.Code)
            .ThenBy(price => price.MaterialUnit.Code)
            .ThenBy(price => price.CurrencyCode)
            .ToListAsync(cancellationToken);
        return Ok(prices.Select(ToDto));
    }

    [HttpPost]
    public async Task<ActionResult<MaterialUnitPriceDto>> Create(
        [FromBody] SaveMaterialUnitPriceRequest request,
        CancellationToken cancellationToken)
    {
        var (currencyCode, error) = await ValidateAsync(request, cancellationToken);
        if (error is not null) return BadRequest(error);
        if (await HasDuplicateAsync(request, null, currencyCode!, cancellationToken))
            return Conflict("Bu malzeme, birim ve para birimi için birim fiyat zaten tanımlı.");

        var price = new MaterialUnitPrice
        {
            ItemId = request.ItemId,
            MaterialUnitId = request.MaterialUnitId,
            CurrencyCode = currencyCode!,
            UnitPrice = request.UnitPrice,
            IsActive = request.IsActive,
        };
        db.MaterialUnitPrices.Add(price);
        await db.SaveChangesAsync(cancellationToken);
        return CreatedAtAction(nameof(GetAll), new { }, await FindDtoAsync(price.Id, cancellationToken));
    }

    [HttpPut("{id:int}")]
    public async Task<ActionResult<MaterialUnitPriceDto>> Update(
        int id,
        [FromBody] SaveMaterialUnitPriceRequest request,
        CancellationToken cancellationToken)
    {
        var price = await db.MaterialUnitPrices.FindAsync([id], cancellationToken);
        if (price is null) return NotFound("Malzeme birim fiyatı bulunamadı.");

        var (currencyCode, error) = await ValidateAsync(request, cancellationToken);
        if (error is not null) return BadRequest(error);
        if (await HasDuplicateAsync(request, id, currencyCode!, cancellationToken))
            return Conflict("Bu malzeme, birim ve para birimi için birim fiyat zaten tanımlı.");

        price.ItemId = request.ItemId;
        price.MaterialUnitId = request.MaterialUnitId;
        price.CurrencyCode = currencyCode!;
        price.UnitPrice = request.UnitPrice;
        price.IsActive = request.IsActive;
        await db.SaveChangesAsync(cancellationToken);
        return Ok(await FindDtoAsync(price.Id, cancellationToken));
    }

    private async Task<(string? CurrencyCode, string? Error)> ValidateAsync(
        SaveMaterialUnitPriceRequest request,
        CancellationToken cancellationToken)
    {
        if (request.ItemId <= 0 ||
            !await db.Items.AnyAsync(item => item.Id == request.ItemId, cancellationToken))
            return (null, "Geçerli bir malzeme seçin.");
        if (request.MaterialUnitId <= 0 ||
            !await db.MaterialUnits.AnyAsync(unit => unit.Id == request.MaterialUnitId, cancellationToken))
            return (null, "Geçerli bir malzeme birimi seçin.");
        if (request.UnitPrice < 0)
            return (null, "Birim fiyat negatif olamaz.");

        var currencyCode = request.CurrencyCode?.Trim().ToUpperInvariant();
        if (string.IsNullOrWhiteSpace(currencyCode))
            return (null, "Para birimi zorunludur.");
        if (currencyCode.Length > 40)
            return (null, "Para birimi kodu en fazla 40 karakter olabilir.");
        var currency = await db.FinanceDefinitions
            .Where(definition => definition.Kind == FinanceDefinitionKinds.Currency &&
                definition.Code == currencyCode)
            .Select(definition => new { definition.IsActive })
            .SingleOrDefaultAsync(cancellationToken);
        if (currency is null)
            return (null, "Önce para birimini tanımlayın.");
        if (request.IsActive &&
            (!currency.IsActive ||
             !await db.Items.AnyAsync(item => item.Id == request.ItemId && item.IsActive, cancellationToken) ||
             !await db.MaterialUnits.AnyAsync(unit => unit.Id == request.MaterialUnitId && unit.IsActive, cancellationToken)))
            return (null, "Aktif fiyat için malzeme, birim ve para birimi etkin olmalıdır.");

        return (currencyCode, null);
    }

    private Task<bool> HasDuplicateAsync(
        SaveMaterialUnitPriceRequest request,
        int? exceptId,
        string currencyCode,
        CancellationToken cancellationToken) =>
        db.MaterialUnitPrices.AnyAsync(price =>
            price.ItemId == request.ItemId &&
            price.MaterialUnitId == request.MaterialUnitId &&
            price.CurrencyCode == currencyCode &&
            (!exceptId.HasValue || price.Id != exceptId.Value),
            cancellationToken);

    private async Task<MaterialUnitPriceDto?> FindDtoAsync(int id, CancellationToken cancellationToken)
    {
        var price = await db.MaterialUnitPrices
            .AsNoTracking()
            .Include(item => item.Item)
            .Include(item => item.MaterialUnit)
            .Where(price => price.Id == id)
            .SingleOrDefaultAsync(cancellationToken);
        return price is null ? null : ToDto(price);
    }

    private static MaterialUnitPriceDto ToDto(MaterialUnitPrice price) =>
        new(
            price.Id,
            price.ItemId,
            price.Item.Code,
            price.Item.Name,
            price.MaterialUnitId,
            price.MaterialUnit.Code,
            price.MaterialUnit.Name,
            price.CurrencyCode,
            price.UnitPrice,
            price.IsActive);
}

public sealed record SaveMaterialUnitPriceRequest(
    int ItemId,
    int MaterialUnitId,
    string? CurrencyCode,
    decimal UnitPrice,
    bool IsActive);

public sealed record MaterialUnitPriceDto(
    int Id,
    int ItemId,
    string ItemCode,
    string ItemName,
    int MaterialUnitId,
    string UnitCode,
    string UnitName,
    string CurrencyCode,
    decimal UnitPrice,
    bool IsActive);

[ApiController]
[Route("api/material-vat-definitions")]
public sealed class MaterialVatDefinitionsController(AppDbContext db) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IEnumerable<MaterialVatDefinition>>> GetAll(CancellationToken cancellationToken) =>
        Ok(await db.MaterialVatDefinitions
            .AsNoTracking()
            .OrderBy(item => item.Code)
            .ToListAsync(cancellationToken));

    [HttpPost]
    public async Task<ActionResult<MaterialVatDefinition>> Create(
        [FromBody] SaveMaterialVatDefinitionRequest request,
        CancellationToken cancellationToken)
    {
        var (code, name, error) = Validate(request);
        if (error is not null) return BadRequest(error);
        if (await db.MaterialVatDefinitions.AnyAsync(item => item.Code == code, cancellationToken))
            return Conflict("Bu KDV kodu zaten kullanılıyor.");

        var definition = new MaterialVatDefinition { Code = code!, Name = name!, IsActive = request.IsActive };
        db.MaterialVatDefinitions.Add(definition);
        await db.SaveChangesAsync(cancellationToken);
        return CreatedAtAction(nameof(GetAll), new { }, definition);
    }

    [HttpPut("{id:int}")]
    public async Task<ActionResult<MaterialVatDefinition>> Update(
        int id,
        [FromBody] SaveMaterialVatDefinitionRequest request,
        CancellationToken cancellationToken)
    {
        var definition = await db.MaterialVatDefinitions.FindAsync([id], cancellationToken);
        if (definition is null) return NotFound("KDV tanımı bulunamadı.");

        var (code, name, error) = Validate(request);
        if (error is not null) return BadRequest(error);
        if (await db.MaterialVatDefinitions.AnyAsync(
                item => item.Id != id && item.Code == code,
                cancellationToken))
            return Conflict("Bu KDV kodu zaten kullanılıyor.");

        definition.Code = code!;
        definition.Name = name!;
        definition.IsActive = request.IsActive;
        await db.SaveChangesAsync(cancellationToken);
        return Ok(definition);
    }

    private static (string? Code, string? Name, string? Error) Validate(SaveMaterialVatDefinitionRequest request)
    {
        var code = request.Code?.Trim();
        var name = request.Name?.Trim();
        if (string.IsNullOrWhiteSpace(code)) return (null, null, "KDV kodu zorunludur.");
        if (code.Length > 40) return (null, null, "KDV kodu en fazla 40 karakter olabilir.");
        if (string.IsNullOrWhiteSpace(name)) return (null, null, "KDV tanımı zorunludur.");
        if (name.Length > 150) return (null, null, "KDV tanımı en fazla 150 karakter olabilir.");
        return (code, name, null);
    }
}

public sealed record SaveMaterialVatDefinitionRequest(string? Code, string? Name, bool IsActive);
