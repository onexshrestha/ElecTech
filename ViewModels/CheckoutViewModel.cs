using System.ComponentModel.DataAnnotations;
namespace ElecTech.ViewModels;
public class CheckoutViewModel
{
    [Required, StringLength(120)] public string CustomerName { get; set; } = "";
    [Required, EmailAddress] public string Email { get; set; } = "";
    [Required, Phone] public string Phone { get; set; } = "";
    [Required, StringLength(250)] public string ShippingAddress { get; set; } = "";
}