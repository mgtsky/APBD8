using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace APBD8.Domain.Entities;

public class Component
{
    [Key]
    [MaxLength(10)]
    public string Code { get; set; } = null!;

    [Required, MaxLength(300)]
    public string Name { get; set; } = null!;

    [Required, Column(TypeName = "nvarchar(max)")]
    public string Description { get; set; } = null!;

    public int ComponentManufacturersId { get; set; }
    public ComponentManufacturer ComponentManufacturer { get; set; } = null!;

    public int ComponentTypesId { get; set; }
    public ComponentType ComponentType { get; set; } = null!;

    public ICollection<PcComponent> PcComponents { get; set; } = new List<PcComponent>();
}