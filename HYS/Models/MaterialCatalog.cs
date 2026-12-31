using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HYS.Models;

public sealed class MaterialSpecialCode
{
    public int Id { get; set; }

    [Required, MaxLength(40)]
    public string GroupCode { get; set; } = string.Empty;

    [Required, MaxLength(40)]
    public string Code { get; set; } = string.Empty;

    [Required, MaxLength(150)]
    public string Name { get; set; } = string.Empty;

    public bool IsActive { get; set; } = true;
}

public sealed class MaterialUnit
{
    public int Id { get; set; }

    [Required, MaxLength(30)]
    public string Code { get; set; } = string.Empty;

    [Required, MaxLength(100)]
    public string Name { get; set; } = string.Empty;

    [MaxLength(20)]
    public string? Symbol { get; set; }

    public int DecimalPlaces { get; set; } = 2;

    public bool IsActive { get; set; } = true;
}

public sealed class MaterialVatDefinition
{
    public int Id { get; set; }

    [Required, MaxLength(40)]
    public string Code { get; set; } = string.Empty;

    [Required, MaxLength(150)]
    public string Name { get; set; } = string.Empty;

    public bool IsActive { get; set; } = true;
}

public sealed class MaterialUnitPrice
{
    public int Id { get; set; }

    public int ItemId { get; set; }

    public Item Item { get; set; } = null!;

    public int MaterialUnitId { get; set; }

    public MaterialUnit MaterialUnit { get; set; } = null!;

    [Required, MaxLength(40)]
    public string CurrencyCode { get; set; } = string.Empty;

    [Column(TypeName = "decimal(18,6)")]
    public decimal UnitPrice { get; set; }

    public bool IsActive { get; set; } = true;
}
