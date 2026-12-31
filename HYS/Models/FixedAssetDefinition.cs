using System.ComponentModel.DataAnnotations;

namespace HYS.Models;

public static class FixedAssetDefinitionKinds
{
    public const string Status = "status";
    public const string Type = "type";
    public const string Group = "group";
    public const string Section = "section";
    public const string UsagePlace = "usage-place";
    public const string Operation = "operation";
    public const string Project = "project";
    public const string Brand = "brand";
    public const string Model = "model";

    public static readonly IReadOnlyDictionary<string, string> Labels = new Dictionary<string, string>(StringComparer.Ordinal)
    {
        [Status] = "Varlık Durumu",
        [Type] = "Varlık Türü",
        [Group] = "Grup",
        [Section] = "Kısım",
        [UsagePlace] = "Sarf Yeri",
        [Operation] = "İşletme",
        [Project] = "Proje",
        [Brand] = "Marka",
        [Model] = "Model",
    };
}

public sealed class FixedAssetDefinition
{
    public int Id { get; set; }

    [Required, MaxLength(40)]
    public string Kind { get; set; } = string.Empty;

    [Required, MaxLength(40)]
    public string Code { get; set; } = string.Empty;

    [Required, MaxLength(150)]
    public string Name { get; set; } = string.Empty;

    public int? ProjectId { get; set; }
    public FixedAssetDefinition? Project { get; set; }

    public int? CategoryDefinitionId { get; set; }
    public FixedAssetDefinition? CategoryDefinition { get; set; }

    public int? BrandDefinitionId { get; set; }
    public FixedAssetDefinition? BrandDefinition { get; set; }

    public bool IsActive { get; set; } = true;
    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
}

public sealed record SaveFixedAssetDefinitionRequest(
    string? Kind,
    string? Code,
    string? Name,
    bool IsActive,
    int? ProjectId = null,
    int? CategoryDefinitionId = null,
    int? BrandDefinitionId = null);
