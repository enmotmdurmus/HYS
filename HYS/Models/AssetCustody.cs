using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HYS.Models;

public sealed class AssetCustody
{
    public int Id { get; set; }
    public int AssetId { get; set; }
    public FixedAsset Asset { get; set; } = null!;

    public int? PersonnelId { get; set; }
    public Personnel? Personnel { get; set; }

    [Required, MaxLength(150)]
    public string RecipientName { get; set; } = string.Empty;

    [MaxLength(120)]
    public string? Department { get; set; }

    public DateTime AssignedAt { get; set; } = DateTime.UtcNow;
    public DateTime? ReturnedAt { get; set; }

    [Column(TypeName = "nvarchar(max)")]
    public string? AssignmentNote { get; set; }

    [Column(TypeName = "nvarchar(max)")]
    public string? ReturnNote { get; set; }

    [MaxLength(20)]
    public string? ReturnDestinationType { get; set; }

    [MaxLength(200)]
    public string? ReturnDestinationName { get; set; }

    public int? ReturnWarehouseId { get; set; }
    public Warehouse? ReturnWarehouse { get; set; }

    [MaxLength(120)]
    public string? ReturnDepartment { get; set; }
}

public sealed class AssignAssetRequest
{
    public int AssetId { get; set; }
    public int PersonnelId { get; set; }
    public string? AssignmentNote { get; set; }
}

public sealed class ReturnAssetRequest
{
    public string DestinationType { get; set; } = string.Empty;
    public int? WarehouseId { get; set; }
    public string? Department { get; set; }
    public string? ReturnNote { get; set; }
}

public sealed class TransferAssetRequest
{
    public int PersonnelId { get; set; }
    public string? AssignmentNote { get; set; }
}
