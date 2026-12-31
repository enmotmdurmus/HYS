using HYS.Data;
using HYS.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace HYS.Controllers;

[ApiController]
[Route("api/material-categories")]
public sealed class MaterialCategoriesController(AppDbContext db) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IEnumerable<MaterialCategory>>> GetAll(CancellationToken cancellationToken) =>
        Ok(await db.MaterialCategories
            .AsNoTracking()
            .OrderBy(category => category.Code)
            .ToListAsync(cancellationToken));

    [HttpPost]
    public async Task<ActionResult<MaterialCategory>> Create(
        [FromBody] SaveMaterialCategoryRequest request,
        CancellationToken cancellationToken)
    {
        var (code, name, error) = Validate(request);
        if (error is not null) return BadRequest(error);
        if (await db.MaterialCategories.AnyAsync(category => category.Code == code, cancellationToken))
            return Conflict("Bu kategori kodu zaten kullanılıyor.");

        var category = new MaterialCategory { Code = code!, Name = name!, IsActive = request.IsActive };
        db.MaterialCategories.Add(category);
        await db.SaveChangesAsync(cancellationToken);
        return CreatedAtAction(nameof(GetAll), new { }, category);
    }

    [HttpPut("{id:int}")]
    public async Task<ActionResult<MaterialCategory>> Update(
        int id,
        [FromBody] SaveMaterialCategoryRequest request,
        CancellationToken cancellationToken)
    {
        var category = await db.MaterialCategories.FindAsync([id], cancellationToken);
        if (category is null) return NotFound("Kategori bulunamadı.");

        var (code, name, error) = Validate(request);
        if (error is not null) return BadRequest(error);
        if (await db.MaterialCategories.AnyAsync(
                item => item.Id != id && item.Code == code,
                cancellationToken))
            return Conflict("Bu kategori kodu zaten kullanılıyor.");

        category.Code = code!;
        category.Name = name!;
        category.IsActive = request.IsActive;
        await db.SaveChangesAsync(cancellationToken);
        return Ok(category);
    }

    private static (string? Code, string? Name, string? Error) Validate(SaveMaterialCategoryRequest request)
    {
        var code = request.Code?.Trim();
        var name = request.Name?.Trim();
        if (string.IsNullOrWhiteSpace(code)) return (null, null, "Kategori kodu zorunludur.");
        if (code.Length > 40) return (null, null, "Kategori kodu en fazla 40 karakter olabilir.");
        if (string.IsNullOrWhiteSpace(name)) return (null, null, "Kategori adı zorunludur.");
        if (name.Length > 150) return (null, null, "Kategori adı en fazla 150 karakter olabilir.");
        return (code, name, null);
    }
}

public sealed record SaveMaterialCategoryRequest(string? Code, string? Name, bool IsActive);
