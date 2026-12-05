using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
namespace ElecTech.Models;
public class Product
{
    public int Id { get; set; }
    [Required, StringLength(140)] public string Name { get; set; } = "";
    [Required] public int CategoryId { get; set; }
    public Category? Category { get; set; }
    [Required, StringLength(80)] public string Brand { get; set; } = "";
    [Column(TypeName="decimal(10,2)")] public decimal Price { get; set; }
    [Column(TypeName="decimal(3,2)")] public decimal Rating { get; set; } = 4.5m;
    public int Stock { get; set; } = 10;
    [StringLength(600)] public string Description { get; set; } = "";
    [StringLength(500)] public string? ImageUrl { get; set; }
    public string SpecificationsJson { get; set; } = "{}";
    public bool IsFeatured { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}