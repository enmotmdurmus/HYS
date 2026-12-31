using HYS.Data;
using HYS.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace HYS.Controllers;

[ApiController]
[Route("api/asset-custodies")]
public sealed class AssetCustodiesController : ControllerBase
{
    private const string WarehouseDestination = "warehouse";
    private const string DepartmentDestination = "department";
    private const string PersonnelDestination = "personnel";
    private readonly AppDbContext _db;

    public AssetCustodiesController(AppDbContext db) => _db = db;

    [HttpGet]
    public async Task<IActionResult> GetAll([FromQuery] bool activeOnly = false, CancellationToken cancellationToken = default)
    {
        var query = _db.AssetCustodies.AsNoTracking().Include(record => record.Asset).AsQueryable();
        if (activeOnly) query = query.Where(record => record.ReturnedAt == null);

        var records = await query
            .OrderByDescending(record => record.ReturnedAt == null)
            .ThenByDescending(record => record.AssignedAt)
            .ToListAsync(cancellationToken);
        return Ok(records.Select(ToResponse));
    }

    [HttpGet("lookups")]
    public async Task<IActionResult> GetLookups(CancellationToken cancellationToken)
    {
        var personnel = await _db.Personnel
            .AsNoTracking()
            .Where(person => person.IsActive)
            .OrderBy(person => person.Name)
            .ThenBy(person => person.Id)
            .Select(person => new { person.Id, person.Name, person.Department })
            .ToListAsync(cancellationToken);
        var warehouses = await _db.Warehouses
            .AsNoTracking()
            .Where(warehouse => warehouse.IsActive)
            .OrderBy(warehouse => warehouse.Name)
            .ThenBy(warehouse => warehouse.Id)
            .Select(warehouse => new { warehouse.Id, warehouse.Code, warehouse.Name, warehouse.IsDefault })
            .ToListAsync(cancellationToken);
        return Ok(new { personnel, warehouses });
    }

    [HttpPost]
    public async Task<IActionResult> Assign([FromBody] AssignAssetRequest request, CancellationToken cancellationToken)
    {
        if (request.AssetId <= 0) return BadRequest("Demirbaş seçin.");
        if (request.PersonnelId <= 0) return BadRequest("Teslim alan personeli seçin.");
        if (request.AssignmentNote?.Trim() is { Length: > 2000 }) return BadRequest("Zimmet notu en fazla 2000 karakter olabilir.");

        var asset = await _db.FixedAssets
            .Where(item => item.Id == request.AssetId)
            .Select(item => new { item.Id, item.Code, item.Name, item.IsActive })
            .FirstOrDefaultAsync(cancellationToken);
        if (asset is null) return NotFound("Demirbaş bulunamadı.");
        if (!asset.IsActive) return BadRequest("Pasif demirbaşa zimmet verilemez.");
        var person = await _db.Personnel
            .Where(item => item.Id == request.PersonnelId && item.IsActive)
            .Select(item => new { item.Id, item.Name, item.Department })
            .FirstOrDefaultAsync(cancellationToken);
        if (person is null) return BadRequest("Aktif bir personel seçin.");
        if (await _db.AssetCustodies.AnyAsync(record => record.AssetId == asset.Id && record.ReturnedAt == null, cancellationToken))
            return Conflict("Bu demirbaş hâlihazırda zimmetli.");

        var record = new AssetCustody
        {
            AssetId = asset.Id,
            PersonnelId = person.Id,
            RecipientName = person.Name,
            Department = Clean(person.Department),
            AssignmentNote = Clean(request.AssignmentNote),
            AssignedAt = DateTime.UtcNow,
        };
        _db.AssetCustodies.Add(record);
        try
        {
            await _db.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateException)
        {
            return Conflict("Bu demirbaş için başka bir zimmet kaydı aynı anda oluşturulmuş. Listeyi yenileyin.");
        }

        return StatusCode(StatusCodes.Status201Created, ToResponse(record, asset.Code, asset.Name));
    }

    [HttpPost("{id:int}/transfer")]
    public async Task<IActionResult> Transfer(int id, [FromBody] TransferAssetRequest request, CancellationToken cancellationToken)
    {
        if (request.PersonnelId <= 0) return BadRequest("Teslim alacak personeli seçin.");
        if (request.AssignmentNote?.Trim() is { Length: > 2000 }) return BadRequest("Zimmet notu en fazla 2000 karakter olabilir.");

        var person = await _db.Personnel
            .Where(item => item.Id == request.PersonnelId && item.IsActive)
            .Select(item => new { item.Id, item.Name, item.Department })
            .FirstOrDefaultAsync(cancellationToken);
        if (person is null) return BadRequest("Aktif bir personel seçin.");

        await using var transaction = await _db.Database.BeginTransactionAsync(cancellationToken);
        var current = await _db.AssetCustodies
            .FirstOrDefaultAsync(record => record.Id == id, cancellationToken);
        if (current is null) return NotFound("Zimmet kaydı bulunamadı.");
        if (current.ReturnedAt.HasValue) return Conflict("Yalnızca aktif zimmet başka personele devredilebilir.");
        if (current.PersonnelId == person.Id) return BadRequest("Zimmet farklı bir personele devredilmelidir.");
        var asset = await _db.FixedAssets
            .Where(item => item.Id == current.AssetId)
            .Select(item => new { item.Code, item.Name })
            .FirstAsync(cancellationToken);

        var transferredAt = DateTime.UtcNow;
        current.ReturnedAt = transferredAt;
        current.ReturnDestinationType = PersonnelDestination;
        current.ReturnDestinationName = person.Name;
        current.ReturnNote = "Kişiler arası zimmet devri.";
        var next = new AssetCustody
        {
            AssetId = current.AssetId,
            PersonnelId = person.Id,
            RecipientName = person.Name,
            Department = Clean(person.Department),
            AssignmentNote = Clean(request.AssignmentNote),
            AssignedAt = transferredAt,
        };

        try
        {
            await _db.SaveChangesAsync(cancellationToken);
            _db.AssetCustodies.Add(next);
            await _db.SaveChangesAsync(cancellationToken);
            await transaction.CommitAsync(cancellationToken);
        }
        catch (DbUpdateException)
        {
            return Conflict("Zimmet devri kaydedilemedi. Listeyi yenileyip tekrar deneyin.");
        }

        return StatusCode(StatusCodes.Status201Created, ToResponse(next, asset.Code, asset.Name));
    }

    [HttpPost("{id:int}/return")]
    public async Task<IActionResult> Return(int id, [FromBody] ReturnAssetRequest request, CancellationToken cancellationToken)
    {
        if (request.ReturnNote?.Trim() is { Length: > 2000 }) return BadRequest("İade notu en fazla 2000 karakter olabilir.");
        if (request.DestinationType is not (WarehouseDestination or DepartmentDestination))
            return BadRequest("İade hedefi depo veya departman olmalıdır.");

        var record = await _db.AssetCustodies.FirstOrDefaultAsync(item => item.Id == id, cancellationToken);
        if (record is null) return NotFound("Zimmet kaydı bulunamadı.");
        if (record.ReturnedAt.HasValue) return Conflict("Bu demirbaş için iade daha önce kaydedilmiş.");
        var asset = await _db.FixedAssets
            .Where(item => item.Id == record.AssetId)
            .Select(item => new { item.Code, item.Name })
            .FirstAsync(cancellationToken);

        int? warehouseId = null;
        string destinationName;
        string? department = null;
        if (request.DestinationType == WarehouseDestination)
        {
            if (request.WarehouseId is not > 0) return BadRequest("İade edilecek depoyu seçin.");
            var selectedWarehouse = await _db.Warehouses
                .Where(item => item.Id == request.WarehouseId && item.IsActive)
                .Select(item => new { item.Id, item.Name })
                .FirstOrDefaultAsync(cancellationToken);
            if (selectedWarehouse is null) return BadRequest("Aktif bir depo seçin.");
            warehouseId = selectedWarehouse.Id;
            destinationName = selectedWarehouse.Name;
        }
        else
        {
            department = Clean(request.Department);
            if (department is null) return BadRequest("İade edilecek departmanı girin.");
            if (department.Length > 120) return BadRequest("Departman adı en fazla 120 karakter olabilir.");
            destinationName = department;
        }

        record.ReturnedAt = DateTime.UtcNow;
        record.ReturnDestinationType = request.DestinationType;
        record.ReturnDestinationName = destinationName;
        record.ReturnWarehouseId = warehouseId;
        record.ReturnDepartment = department;
        record.ReturnNote = Clean(request.ReturnNote);
        await _db.SaveChangesAsync(cancellationToken);
        return Ok(ToResponse(record, asset.Code, asset.Name));
    }

    private static object ToResponse(AssetCustody record) => ToResponse(record, record.Asset.Code, record.Asset.Name);

    private static object ToResponse(AssetCustody record, string assetCode, string assetName) => new
    {
        record.Id,
        record.AssetId,
        AssetCode = assetCode,
        AssetName = assetName,
        record.PersonnelId,
        record.RecipientName,
        record.Department,
        record.AssignedAt,
        record.ReturnedAt,
        record.AssignmentNote,
        record.ReturnNote,
        record.ReturnDestinationType,
        record.ReturnDestinationName,
        record.ReturnWarehouseId,
        record.ReturnDepartment,
    };

    private static string? Clean(string? value) => string.IsNullOrWhiteSpace(value) ? null : value.Trim();
}
