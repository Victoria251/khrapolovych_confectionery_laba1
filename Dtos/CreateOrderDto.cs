using System.ComponentModel.DataAnnotations;

namespace ConfectioneryApi.Dtos
{
    // DTO для однієї позиції в новому замовленні
    public class OrderItemDto
    {
        [Required]
        public int PastryId { get; set; }

        [Required]
        [Range(1, 100)]
        public int Quantity { get; set; }
    }

    // DTO для створення цілого замовлення
    public class CreateOrderDto
    {
        [Required]
        public int CustomerId { get; set; }

        [Required]
        public string Status { get; set; } = string.Empty;

        // Замовлення повинно містити хоча б одну позицію
        [MinLength(1, ErrorMessage = "Замовлення повинно містити хоча б один виріб.")]
        public List<OrderItemDto> Items { get; set; } = new();
    }
}