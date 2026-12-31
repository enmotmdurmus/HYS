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
            .Include(definition => definition.CategoryDefinition)
            .Include(definition => definition.BrandDefinition)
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
        error = await ValidateAssociationsAsync(kind!, request, cancellationToken);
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
            CategoryDefinitionId = request.CategoryDefinitionId,
            BrandDefinitionId = request.BrandDefinitionId,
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
        error = await ValidateAssociationsAsync(kind!, request, cancellationToken);
        if (error is not null) return BadRequest(error);
        if (await db.FixedAssetDefinitions.AnyAsync(
                item => item.Kind == kind && item.Code == code && item.Id != id,
                cancellationToken))
            return Conflict("Bu kod aynı varlık tanım listesinde zaten kullanılıyor.");

        definition.Code = code!;
        definition.Name = name!;
        definition.ProjectId = request.ProjectId;
        definition.CategoryDefinitionId = request.CategoryDefinitionId;
        definition.BrandDefinitionId = request.BrandDefinitionId;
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

    private async Task<string?> ValidateAssociationsAsync(
        string kind,
        SaveFixedAssetDefinitionRequest request,
        CancellationToken cancellationToken)
    {
        if (kind != FixedAssetDefinitionKinds.Section && request.ProjectId is not null)
            return "Yalnızca kısım tanımlarına proje bağlanabilir.";
        if (request.ProjectId is not null &&
            !await db.FixedAssetDefinitions.AnyAsync(
                definition => definition.Id == request.ProjectId &&
                    definition.Kind == FixedAssetDefinitionKinds.Project &&
                    definition.IsActive,
                cancellationToken))
            return "Seçilen proje aktif değil veya bulunamadı.";

        if (kind != FixedAssetDefinitionKinds.Brand && request.CategoryDefinitionId is not null)
            return "Yalnızca marka tanımlarına kategori bağlanabilir.";
        if (kind == FixedAssetDefinitionKinds.Brand &&
            (request.CategoryDefinitionId is null ||
             !await db.FixedAssetDefinitions.AnyAsync(
                 definition => definition.Id == request.CategoryDefinitionId &&
                     definition.Kind == FixedAssetDefinitionKinds.Type &&
                     definition.IsActive,
                 cancellationToken)))
            return "Marka için aktif bir kategori seçin.";

        if (kind != FixedAssetDefinitionKinds.Model && request.BrandDefinitionId is not null)
            return "Yalnızca model tanımlarına marka bağlanabilir.";
        if (kind == FixedAssetDefinitionKinds.Model &&
            (request.BrandDefinitionId is null ||
             !await db.FixedAssetDefinitions.AnyAsync(
                 definition => definition.Id == request.BrandDefinitionId &&
                     definition.Kind == FixedAssetDefinitionKinds.Brand &&
                     definition.IsActive,
                 cancellationToken)))
            return "Model için aktif bir marka seçin.";

        return null;
    }
}
