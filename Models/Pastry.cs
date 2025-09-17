using System.ComponentModel.DataAnnotations;

namespace ConfectioneryApi.Models
{
    public class Pastry
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Назва виробу є обов'язковою")]
        public string Name { get; set; } = string.Empty;

        [Range(0.01, 10000, ErrorMessage = "Ціна повинна бути в діапазоні від 0.01 до 10000")]
        public decimal Price { get; set; }
    }
}