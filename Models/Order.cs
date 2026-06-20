using System.ComponentModel.DataAnnotations;

namespace ecommerceAuth.Models;

public class Order
{
    public int Id { get; set; }

    [Required]
    public string CustomerName { get; set; } = "";

    [Required]
    [EmailAddress]
    public string Email { get; set; } = "";

    [Required]
    public string ShippingAddress { get; set; } = "";

    public DateTime OrderDate { get; set; }

    public decimal Total { get; set; }

    public List<OrderItem> Items { get; set; } = new();
}