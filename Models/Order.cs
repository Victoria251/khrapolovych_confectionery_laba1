using System.ComponentModel.DataAnnotations;
using ConfectioneryApi.Models.Validation; 

namespace ConfectioneryApi.Models
{
    public class Order
    {
        public int Id { get; set; }

        [DateInRange(ErrorMessage = "Дата замовлення повинна бути в межах останнього року.")]
        public DateTime OrderTime { get; set; }

        [Required(ErrorMessage = "Статус є обов'язковим")]
        public string Status { get; set; } = string.Empty;

        [Required(ErrorMessage = "Ідентифікатор клієнта є обов'язковим")]
        public int CustomerId { get; set; }
    }
}