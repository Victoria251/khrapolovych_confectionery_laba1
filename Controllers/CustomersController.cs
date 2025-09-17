using Microsoft.AspNetCore.Mvc;
using ConfectioneryApi.Models;
using ConfectioneryApi.Dtos;
using ConfectioneryApi.Data;

namespace ConfectioneryApi.Controllers
{
    [ApiController] // Вказує, що це API-контролер (вмикає автоматичну валідацію моделі та ін.)
    [Route("api/[controller]")] // Визначає маршрут: /api/customers
    public class CustomersController : ControllerBase
    {
        // GET /api/customers - Отримати список всіх клієнтів
        [HttpGet]
        public ActionResult<List<Customer>> GetAllCustomers()
        {
            return Ok(InMemoryStorage.Customers);
        }

        // GET /api/customers/{id} - Отримати клієнта за ID
        [HttpGet("{id}")]
        public ActionResult<Customer> GetCustomerById(int id)
        {
            var customer = InMemoryStorage.Customers.FirstOrDefault(c => c.Id == id);
            if (customer == null)
            {
                return NotFound(); // Повертає 404 Not Found, якщо клієнта не знайдено
            }
            return Ok(customer);
        }

        // POST /api/customers - Створити нового клієнта
        [HttpPost]
        public ActionResult<Customer> CreateCustomer(CreateCustomerDto createDto)
        {
            var newCustomer = new Customer
            {
                Id = InMemoryStorage.GetNextCustomerId(),
                Name = createDto.Name,
                Phone = createDto.Phone
            };
            
            InMemoryStorage.Customers.Add(newCustomer);
            
            // Повертаємо 201 Created з посиланням на новий ресурс та сам об'єкт
            return CreatedAtAction(nameof(GetCustomerById), new { id = newCustomer.Id }, newCustomer);
        }

        // PUT /api/customers/{id} - Оновити існуючого клієнта
        [HttpPut("{id}")]
        public IActionResult UpdateCustomer(int id, UpdateCustomerDto updateDto)
        {
            var customer = InMemoryStorage.Customers.FirstOrDefault(c => c.Id == id);
            if (customer == null)
            {
                return NotFound();
            }

            customer.Name = updateDto.Name;
            customer.Phone = updateDto.Phone;

            return NoContent(); // Повертаємо 204 No Content, що означає успішне оновлення
        }

        // DELETE /api/customers/{id} - Видалити клієнта за ID
        [HttpDelete("{id}")]
        public IActionResult DeleteCustomer(int id)
        {
            var customer = InMemoryStorage.Customers.FirstOrDefault(c => c.Id == id);
            if (customer == null)
            {
                return NotFound();
            }

            InMemoryStorage.Customers.Remove(customer);
            
            return NoContent(); // Повертаємо 204 No Content
        }
        
        // DELETE /api/customers - Видалити ВСІХ клієнтів
        [HttpDelete]
        public IActionResult DeleteAllCustomers()
        {
            InMemoryStorage.Customers.Clear();
            return Ok(new { message = "All customers have been deleted." }); // Повертаємо 200 OK з повідомленням
        }
    }
}