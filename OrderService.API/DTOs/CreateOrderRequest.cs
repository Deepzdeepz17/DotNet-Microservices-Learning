
using System.ComponentModel.DataAnnotations;

namespace OrderService.API.DTOs;

public class CreateOrderRequest
{
    [Range(1, int.MaxValue)]
    public int ProductId { get; set; }

    [Required]
    [MaxLength(100)]
    public string ProductName { get; set; } = string.Empty;

    [Range(typeof(decimal), "0.01", "1000000")]
    public decimal UnitPrice { get; set; }

    [Range(1, 1000)]
    public int Quantity { get; set; }
}
