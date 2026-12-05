using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
namespace ElecTech.Models;
public class Order
{
    public int Id { get; set; }
    [Required] public string UserId { get; set; } = "";
    public ApplicationUser? User { get; set; }
    [Required, StringLength(120)] public string CustomerName { get; set; } = "";
    [Required, EmailAddress] public string Email { get; set; } = "";
    [Required, StringLength(250)] public string ShippingAddress { get; set; } = "";
    [Required, StringLength(40)] public string Phone { get; set; } = "";
    [Column(TypeName="decimal(10,2)")] public decimal TotalAmount { get; set; }
    [StringLength(40)] public string PaymentMethod { get; set; } = "Cash on Delivery";
    [StringLength(40)] public string PaymentStatus { get; set; } = "Pending";
    [StringLength(40)] public string Status { get; set; } = "Placed";
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public ICollection<OrderItem> Items { get; set; } = new List<OrderItem>();
}
public class OrderItem
{
    public int Id { get; set; }
    public int OrderId { get; set; }
    public Order? Order { get; set; }
    public int ProductId { get; set; }
    public string ProductName { get; set; } = "";
    public int Quantity { get; set; }
    [Column(TypeName="decimal(10,2)")] public decimal UnitPrice { get; set; }
}