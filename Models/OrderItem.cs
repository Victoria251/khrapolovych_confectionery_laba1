using System.ComponentModel.DataAnnotations;

namespace ConfectioneryApi.Models
{
    public class OrderItem
    {
        public int Id { get; set; }

        [Required]
        [Range(1, 100, ErrorMessage = "Кількість повинна бути від 1 до 100")]
        public int Quantity { get; set; }

        // Ідентифікатор замовлення, до якого належить ця позиція
        public int OrderId { get; set; }

        // Ідентифікатор кондитерського виробу в цій позиції
        public int PastryId { get; set; }
    }
}