using System.ComponentModel.DataAnnotations;

namespace ConfectioneryApi.Dtos
{
    public class UpdateCustomerDto
    {
        [Required(ErrorMessage = "Ім'я клієнта є обов'язковим")]
        public string Name { get; set; } = string.Empty;

        [Required(ErrorMessage = "Телефон клієнта є обов'язковим")]
        [Phone(ErrorMessage = "Некоректний формат номеру телефону")]
        public string Phone { get; set; } = string.Empty;
    }
}