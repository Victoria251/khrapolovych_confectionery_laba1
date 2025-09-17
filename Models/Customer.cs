using System.ComponentModel.DataAnnotations;

namespace ConfectioneryApi.Models;

public class Customer
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Ім'я клієнта є обов'язковим")]
    public string Name { get; set; } = string.Empty;

    [Required(ErrorMessage = "Телефон клієнта є обов'язковим")]
    [Phone(ErrorMessage = "Некоректний формат номеру телефону")]
    public string Phone { get; set; } = string.Empty;
}