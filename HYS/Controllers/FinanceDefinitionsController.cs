using HYS.Data;
using HYS.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;

namespace HYS.Controllers;

[ApiController]
[Route("api/finance-definitions")]
public sealed class FinanceDefinitionsController(AppDbContext db) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IEnumerable<FinanceDefinitionDto>>> GetAll(CancellationToken cancellationToken) =>
        Ok(await db.FinanceDefinitions
            .AsNoTracking()
            .OrderBy(definition => definition.Kind)
            .ThenBy(definition => definition.Code)
            .Select(definition => new FinanceDefinitionDto(
                definition.Id,
                definition.Kind,
                definition.Code,
                definition.Name,
                definition.CurrencyCode,
                definition.WarehouseId,
                definition.InventoryDirection,
                definition.IsActive,
                definition.IsDefault,
                definition.ResponsiblePersonnelId,
                definition.ResponsiblePersonnel == null ? null : definition.ResponsiblePersonnel.Name,
                definition.Income,
                definition.Expense,
                definition.Balance))
            .ToListAsync(cancellationToken));

    [HttpGet("personnel-lookups")]
    public async Task<ActionResult<IEnumerable<FinancePersonnelLookupDto>>> GetPersonnelLookups(
        CancellationToken cancellationToken)
    {
        if (!User.HasClaim("permission", "finance.read"))
            return StatusCode(StatusCodes.Status403Forbidden, new { message = "Finans tanımlarını görüntülemek için finance.read izni gerekir." });

        return Ok(await db.Personnel
            .AsNoTracking()
            .Where(person => person.IsActive)
            .OrderBy(person => person.Name)
            .ThenBy(person => person.Id)
            .Select(person => new FinancePersonnelLookupDto(person.Id, person.Name))
            .ToListAsync(cancellationToken));
    }

    [HttpPost]
    public async Task<ActionResult<FinanceDefinitionDto>> Create(
        [FromBody] SaveFinanceDefinitionRequest request,
        CancellationToken cancellationToken)
    {
        var (kind, code, name, error) = await ValidateAsync(request, cancellationToken);
        if (error is not null) return BadRequest(error);
        if (await db.FinanceDefinitions.AnyAsync(
                definition => definition.Kind == kind && definition.Code == code,
                cancellationToken))
            return Conflict("Bu finans tanım kodu bu listede zaten kullanılıyor.");

        var definition = new FinanceDefinition
        {
            Kind = kind!,
            Code = code!,
            Name = name!,
            CurrencyCode = Clean(request.CurrencyCode)?.ToUpperInvariant(),
            WarehouseId = request.WarehouseId,
            ResponsiblePersonnelId = request.ResponsiblePersonnelId,
            Income = request.Income,
            Expense = request.Expense,
            Balance = request.Balance,
            InventoryDirection = request.InventoryDirection,
            IsActive = request.IsActive,
            IsDefault = request.IsDefault,
        };
        await using var transaction = request.IsDefault
            ? await db.Database.BeginTransactionAsync(cancellationToken)
            : null;
        await ClearDefaultStatusAsync(definition.Kind, definition.IsDefault, null, cancellationToken);
        db.FinanceDefinitions.Add(definition);
        await db.SaveChangesAsync(cancellationToken);
        var responsiblePersonnelName = await GetResponsiblePersonnelNameAsync(definition, cancellationToken);
        if (transaction is not null) await transaction.CommitAsync(cancellationToken);
        return CreatedAtAction(nameof(GetAll), new { id = definition.Id }, ToDto(definition) with
        {
            ResponsiblePersonnelName = responsiblePersonnelName,
        });
    }

    [HttpPut("{id:int}")]
    public async Task<ActionResult<FinanceDefinitionDto>> Update(
        int id,
        [FromBody] SaveFinanceDefinitionRequest request,
        CancellationToken cancellationToken)
    {
        var definition = await db.FinanceDefinitions.FindAsync([id], cancellationToken);
        if (definition is null) return NotFound("Finans tanımı bulunamadı.");

        var (kind, code, name, error) = await ValidateAsync(request, cancellationToken);
        if (error is not null) return BadRequest(error);
        if (kind != definition.Kind) return BadRequest("Tanım türü değiştirilemez.");
        if (await db.FinanceDefinitions.AnyAsync(
                item => item.Kind == kind && item.Code == code && item.Id != id,
                cancellationToken))
            return Conflict("Bu finans tanım kodu bu listede zaten kullanılıyor.");

        definition.Code = code!;
        definition.Name = name!;
        definition.CurrencyCode = Clean(request.CurrencyCode)?.ToUpperInvariant();
        definition.WarehouseId = request.WarehouseId;
        definition.ResponsiblePersonnelId = request.ResponsiblePersonnelId;
        definition.Income = request.Income;
        definition.Expense = request.Expense;
        definition.Balance = request.Balance;
        definition.InventoryDirection = request.InventoryDirection;
        definition.IsActive = request.IsActive;
        definition.IsDefault = request.IsDefault;
        await using var transaction = request.IsDefault
            ? await db.Database.BeginTransactionAsync(cancellationToken)
            : null;
        await ClearDefaultStatusAsync(definition.Kind, definition.IsDefault, id, cancellationToken);
        await db.SaveChangesAsync(cancellationToken);
        var responsiblePersonnelName = await GetResponsiblePersonnelNameAsync(definition, cancellationToken);
        if (transaction is not null) await transaction.CommitAsync(cancellationToken);
        return Ok(ToDto(definition) with { ResponsiblePersonnelName = responsiblePersonnelName });
    }

    [HttpPut("{id:int}/default")]
    public async Task<ActionResult<FinanceDefinitionDto>> SetDefault(
        int id,
        [FromBody] SetFinanceDefinitionDefaultRequest request,
        CancellationToken cancellationToken)
    {
        var definition = await db.FinanceDefinitions.FindAsync([id], cancellationToken);
        if (definition is null) return NotFound("Finans tanımı bulunamadı.");
        if (definition.Kind != FinanceDefinitionKinds.Status)
            return BadRequest("Varsayılan olarak yalnızca finans durumu işaretlenebilir.");
        if (request.IsDefault && !definition.IsActive)
            return BadRequest("Kullanım dışı finans durumu varsayılan olarak işaretlenemez.");

        await using var transaction = request.IsDefault
            ? await db.Database.BeginTransactionAsync(cancellationToken)
            : null;
        await ClearDefaultStatusAsync(definition.Kind, request.IsDefault, id, cancellationToken);
        definition.IsDefault = request.IsDefault;
        await db.SaveChangesAsync(cancellationToken);
        if (transaction is not null) await transaction.CommitAsync(cancellationToken);
        return Ok(ToDto(definition));
    }

    private async Task<(string? Kind, string? Code, string? Name, string? Error)> ValidateAsync(
        SaveFinanceDefinitionRequest request,
        CancellationToken cancellationToken)
    {
        var kind = request.Kind?.Trim().ToLowerInvariant();
        var code = request.Code?.Trim();
        var name = request.Name?.Trim();
        if (kind is null || !FinanceDefinitionKinds.All.Contains(kind, StringComparer.Ordinal))
            return (null, null, null, "Geçersiz finans tanım türü.");
        if (string.IsNullOrWhiteSpace(code)) return (null, null, null, "Kod zorunludur.");
        if (code.Length > 40) return (null, null, null, "Kod en fazla 40 karakter olabilir.");
        if (string.IsNullOrWhiteSpace(name)) return (null, null, null, "Tanım adı zorunludur.");
        if (name.Length > 150) return (null, null, null, "Tanım adı en fazla 150 karakter olabilir.");
        if (request.CurrencyCode?.Trim().Length > 3) return (null, null, null, "Para birimi kodu en fazla 3 karakter olabilir.");
        if (request.WarehouseId is not null &&
            !await db.Warehouses.AnyAsync(
                warehouse => warehouse.Id == request.WarehouseId && warehouse.IsActive,
                cancellationToken))
            return (null, null, null, "Seçilen depo bulunamadı veya kullanım dışı.");
        if (kind != FinanceDefinitionKinds.Cash && request.WarehouseId is not null)
            return (null, null, null, "Depo yalnızca kasa tanımında seçilebilir.");
        if (kind != FinanceDefinitionKinds.MovementType && request.InventoryDirection is not null)
            return (null, null, null, "Stok yönü yalnızca hareket türünde tanımlanabilir.");
        if (request.IsDefault && kind != FinanceDefinitionKinds.Status)
            return (null, null, null, "Varsayılan olarak yalnızca finans durumu işaretlenebilir.");
        if (request.IsDefault && !request.IsActive)
            return (null, null, null, "Kullanım dışı finans durumu varsayılan olarak işaretlenemez.");
        if (kind is not (FinanceDefinitionKinds.Bank or FinanceDefinitionKinds.Card) &&
            request.ResponsiblePersonnelId is not null)
            return (null, null, null, "Sorumlu personel yalnızca banka ve kart tanımlarında seçilebilir.");
        if (request.ResponsiblePersonnelId is not null &&
            !await db.Personnel.AnyAsync(
                person => person.Id == request.ResponsiblePersonnelId && person.IsActive,
                cancellationToken))
            return (null, null, null, "Seçilen sorumlu personel bulunamadı veya kullanım dışı.");
        if (kind != FinanceDefinitionKinds.Card &&
            (request.Income is not null || request.Expense is not null || request.Balance is not null))
            return (null, null, null, "Gelir, gider ve bakiye yalnızca kart tanımlarında kullanılabilir.");

        return (kind, code, name, null);
    }

    private async Task<string?> GetResponsiblePersonnelNameAsync(
        FinanceDefinition definition,
        CancellationToken cancellationToken)
    {
        if (definition.ResponsiblePersonnelId is null) return null;
        return await db.Personnel
            .AsNoTracking()
            .Where(item => item.Id == definition.ResponsiblePersonnelId)
            .Select(item => item.Name)
            .SingleAsync(cancellationToken);
    }

    private Task<int> ClearDefaultStatusAsync(
        string kind,
        bool isDefault,
        int? exceptId,
        CancellationToken cancellationToken) =>
        kind == FinanceDefinitionKinds.Status && isDefault
            ? db.FinanceDefinitions
                .Where(definition => definition.Kind == FinanceDefinitionKinds.Status &&
                    definition.IsDefault &&
                    definition.Id != exceptId)
                .ExecuteUpdateAsync(
                    setters => setters.SetProperty(definition => definition.IsDefault, false),
                    cancellationToken)
            : Task.FromResult(0);

    private static FinanceDefinitionDto ToDto(FinanceDefinition definition) =>
        new(
            definition.Id,
            definition.Kind,
            definition.Code,
            definition.Name,
            definition.CurrencyCode,
            definition.WarehouseId,
            definition.InventoryDirection,
            definition.IsActive,
            definition.IsDefault,
            definition.ResponsiblePersonnelId,
            definition.ResponsiblePersonnel?.Name,
            definition.Income,
            definition.Expense,
            definition.Balance);

    private static string? Clean(string? value) => string.IsNullOrWhiteSpace(value) ? null : value.Trim();
}

public sealed record SaveFinanceDefinitionRequest(
    [param: Required, MaxLength(40)] string? Kind,
    [param: Required, MaxLength(40)] string? Code,
    [param: Required, MaxLength(150)] string? Name,
    [param: MaxLength(3)] string? CurrencyCode,
    int? WarehouseId,
    ItemMovementType? InventoryDirection,
    bool IsActive,
    bool IsDefault,
    int? ResponsiblePersonnelId = null,
    decimal? Income = null,
    decimal? Expense = null,
    decimal? Balance = null);

public sealed record SetFinanceDefinitionDefaultRequest(bool IsDefault);

public sealed record FinanceDefinitionDto(
    int Id,
    string Kind,
    string Code,
    string Name,
    string? CurrencyCode,
    int? WarehouseId,
    ItemMovementType? InventoryDirection,
    bool IsActive,
    bool IsDefault,
    int? ResponsiblePersonnelId = null,
    string? ResponsiblePersonnelName = null,
    decimal? Income = null,
    decimal? Expense = null,
    decimal? Balance = null);

public sealed record FinancePersonnelLookupDto(int Id, string Name);
