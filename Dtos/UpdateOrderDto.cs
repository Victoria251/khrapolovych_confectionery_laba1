using System.ComponentModel.DataAnnotations;

namespace ConfectioneryApi.Dtos
{
    // Ми можемо перевикористати OrderItemDto, який вже є у файлі CreateOrderDto.cs
    // Але для ясності можна визначити його і тут.

    // DTO для оновлення цілого замовлення
    public class UpdateOrderDto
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