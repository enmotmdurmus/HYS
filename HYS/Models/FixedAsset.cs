using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HYS.Models;

public sealed class FixedAsset
{
    public int Id { get; set; }

    [Required, MaxLength(40)]
    public string Code { get; set; } = string.Empty;

    [Required, MaxLength(150)]
    public string Name { get; set; } = string.Empty;

    [Required, MaxLength(80)]
    public string Category { get; set; } = "Genel";

    public int? StatusDefinitionId { get; set; }
    public FixedAssetDefinition? StatusDefinition { get; set; }

    public int? TypeDefinitionId { get; set; }
    public FixedAssetDefinition? TypeDefinition { get; set; }

    public int? GroupDefinitionId { get; set; }
    public FixedAssetDefinition? GroupDefinition { get; set; }

    public int? SectionDefinitionId { get; set; }
    public FixedAssetDefinition? SectionDefinition { get; set; }

    public int? UsagePlaceDefinitionId { get; set; }
    public FixedAssetDefinition? UsagePlaceDefinition { get; set; }

    public int? OperationDefinitionId { get; set; }
    public FixedAssetDefinition? OperationDefinition { get; set; }

    public int? ProjectDefinitionId { get; set; }
    public FixedAssetDefinition? ProjectDefinition { get; set; }

    [MaxLength(40)]
    public string? ParentAssetCode { get; set; }

    [MaxLength(200)]
    public string? Address { get; set; }

    [MaxLength(100)]
    public string? ExpenseCenter { get; set; }

    [MaxLength(100)]
    public string? BarcodeCode { get; set; }

    [Column(TypeName = "decimal(18,2)")]
    public decimal? MaintenanceScore { get; set; }

    [Column(TypeName = "decimal(18,2)")]
    public decimal? MinuteProductionCost { get; set; }

    [MaxLength(5)]
    public string? MinuteProductionCurrencyCode { get; set; }

    [Column(TypeName = "decimal(18,2)")]
    public decimal? MaintenanceCost { get; set; }

    [MaxLength(5)]
    public string? MaintenanceCurrencyCode { get; set; }

    [Column(TypeName = "decimal(18,2)")]
    public decimal? DowntimeCost { get; set; }

    [MaxLength(5)]
    public string? DowntimeCurrencyCode { get; set; }

    [MaxLength(5)]
    public string? PurchaseCurrencyCode { get; set; }

    public bool IsLine { get; set; }
    public bool IsCirculatingAsset { get; set; }
    public bool IsRentalAsset { get; set; }
    public bool IsMainAsset { get; set; }

    [MaxLength(100)]
    public string? Brand { get; set; }

    public int? BrandId { get; set; }

    [MaxLength(100)]
    public string? Model { get; set; }

    public int? ModelId { get; set; }

    [MaxLength(100)]
    public string? SerialNumber { get; set; }

    [MaxLength(50)]
    public string? PlateNumber { get; set; }

    [MaxLength(50)]
    public string? DoorNumber { get; set; }

    [MaxLength(150)]
    public string? OwnerName { get; set; }

    public int? CurrentId { get; set; }
    public CurrentAccount? OwnerCurrent { get; set; }

    [MaxLength(100)]
    public string? ChassisNumber { get; set; }

    [MaxLength(100)]
    public string? EngineNumber { get; set; }

    [MaxLength(80)]
    public string? Color { get; set; }

    public int? ColorId { get; set; }

    [MaxLength(100)]
    public string? ResponsibleName { get; set; }

    [MaxLength(40)]
    public string? ResponsiblePhone { get; set; }

    public bool RequiresMaintenance { get; set; }

    public DateTime? PurchaseDate { get; set; }

    [Column(TypeName = "decimal(18,2)")]
    public decimal? PurchaseCost { get; set; }

    public string? Description { get; set; }
    public bool IsActive { get; set; } = true;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
