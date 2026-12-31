using HYS.Data;
using HYS.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace HYS.Controllers;

[ApiController]
[Route("api/fixed-asset-definitions")]
public sealed class FixedAssetDefinitionsController(AppDbContext db) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IEnumerable<FixedAssetDefinition>>> GetAll(CancellationToken cancellationToken) =>
        await db.FixedAssetDefinitions
            .AsNoTracking()
            .Include(definition => definition.Project)
            .OrderBy(definition => definition.Kind)
            .ThenBy(definition => definition.Code)
            .ToListAsync(cancellationToken);

    [HttpPost]
    public async Task<ActionResult<FixedAssetDefinition>> Create(
        [FromBody] SaveFixedAssetDefinitionRequest request,
        CancellationToken cancellationToken)
    {
        var (kind, code, name, error) = Validate(request);
        if (error is not null) return BadRequest(error);
        error = await ValidateProjectAssociationAsync(kind!, request.ProjectId, cancellationToken);
        if (error is not null) return BadRequest(error);
        if (await db.FixedAssetDefinitions.AnyAsync(
                definition => definition.Kind == kind && definition.Code == code,
                cancellationToken))
            return Conflict("Bu kod aynı varlık tanım listesinde zaten kullanılıyor.");

        var definition = new FixedAssetDefinition
        {
            Kind = kind!,
            Code = code!,
            Name = name!,
            ProjectId = request.ProjectId,
            IsActive = request.IsActive,
        };
        db.FixedAssetDefinitions.Add(definition);
        await db.SaveChangesAsync(cancellationToken);
        return CreatedAtAction(nameof(GetAll), new { id = definition.Id }, definition);
    }

    [HttpPut("{id:int}")]
    public async Task<ActionResult<FixedAssetDefinition>> Update(
        int id,
        [FromBody] SaveFixedAssetDefinitionRequest request,
        CancellationToken cancellationToken)
    {
        var definition = await db.FixedAssetDefinitions.FindAsync([id], cancellationToken);
        if (definition is null) return NotFound("Varlık tanımı bulunamadı.");

        var (kind, code, name, error) = Validate(request);
        if (error is not null) return BadRequest(error);
        if (kind != definition.Kind) return BadRequest("Tanım türü değiştirilemez.");
        error = await ValidateProjectAssociationAsync(kind!, request.ProjectId, cancellationToken);
        if (error is not null) return BadRequest(error);
        if (await db.FixedAssetDefinitions.AnyAsync(
                item => item.Kind == kind && item.Code == code && item.Id != id,
                cancellationToken))
            return Conflict("Bu kod aynı varlık tanım listesinde zaten kullanılıyor.");

        definition.Code = code!;
        definition.Name = name!;
        definition.ProjectId = request.ProjectId;
        definition.IsActive = request.IsActive;
        await db.SaveChangesAsync(cancellationToken);
        return Ok(definition);
    }

    private static (string? Kind, string? Code, string? Name, string? Error) Validate(
        SaveFixedAssetDefinitionRequest request)
    {
        var kind = request.Kind?.Trim().ToLowerInvariant();
        var code = request.Code?.Trim();
        var name = request.Name?.Trim();
        if (kind is null || !FixedAssetDefinitionKinds.Labels.ContainsKey(kind))
            return (null, null, null, "Geçersiz varlık tanım türü.");
        if (string.IsNullOrWhiteSpace(code)) return (null, null, null, "Kod zorunludur.");
        if (code.Length > 40) return (null, null, null, "Kod en fazla 40 karakter olabilir.");
        if (string.IsNullOrWhiteSpace(name)) return (null, null, null, "Tanım zorunludur.");
        if (name.Length > 150) return (null, null, null, "Tanım en fazla 150 karakter olabilir.");
        return (kind, code, name, null);
    }

    private async Task<string?> ValidateProjectAssociationAsync(
        string kind,
        int? projectId,
        CancellationToken cancellationToken)
    {
        if (kind != FixedAssetDefinitionKinds.Section && projectId is not null)
            return "Yalnızca kısım tanımlarına proje bağlanabilir.";
        if (projectId is not null &&
            !await db.FixedAssetDefinitions.AnyAsync(
                definition => definition.Id == projectId &&
                    definition.Kind == FixedAssetDefinitionKinds.Project &&
                    definition.IsActive,
                cancellationToken))
            return "Seçilen proje aktif değil veya bulunamadı.";
        return null;
    }
}
