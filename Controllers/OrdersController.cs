using Microsoft.AspNetCore.Mvc;
using ConfectioneryApi.Models;
using ConfectioneryApi.Dtos;
using ConfectioneryApi.Data;
using System.Linq;
using System.Collections.Generic;
using System;

namespace ConfectioneryApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")] // Маршрут: /api/orders
    public class OrdersController : ControllerBase
    {
        // GET /api/orders - Отримати всі замовлення
        [HttpGet]
        public ActionResult<IEnumerable<Order>> GetAllOrders()
        {
            return Ok(InMemoryStorage.Orders);
        }

        // GET /api/orders/{id} - Отримати замовлення за ID разом з його позиціями
        [HttpGet("{id}")]
        public ActionResult<object> GetOrderById(int id)
        {
            var order = InMemoryStorage.Orders.FirstOrDefault(o => o.Id == id);
            if (order == null)
            {
                return NotFound();
            }

            var items = InMemoryStorage.OrderItems.Where(i => i.OrderId == id).ToList();
            
            return Ok(new { OrderDetails = order, Items = items });
        }

        // POST /api/orders - Створити нове замовлення
        [HttpPost]
        public ActionResult<Order> CreateOrder(CreateOrderDto createDto)
        {
            if (!InMemoryStorage.Customers.Any(c => c.Id == createDto.CustomerId))
            {
                return BadRequest($"Клієнта з ID {createDto.CustomerId} не існує.");
            }
            foreach (var item in createDto.Items)
            {
                if (!InMemoryStorage.Pastries.Any(p => p.Id == item.PastryId))
                {
                    return BadRequest($"Виробу з ID {item.PastryId} не існує.");
                }
            }

            var newOrder = new Order
            {
                Id = InMemoryStorage.GetNextOrderId(),
                CustomerId = createDto.CustomerId,
                Status = createDto.Status,
                OrderTime = DateTime.UtcNow
            };
            InMemoryStorage.Orders.Add(newOrder);

            foreach (var itemDto in createDto.Items)
            {
                var newOrderItem = new OrderItem
                {
                    Id = InMemoryStorage.GetNextOrderItemId(),
                    OrderId = newOrder.Id,
                    PastryId = itemDto.PastryId,
                    Quantity = itemDto.Quantity
                };
                InMemoryStorage.OrderItems.Add(newOrderItem);
            }

            return CreatedAtAction(nameof(GetOrderById), new { id = newOrder.Id }, newOrder);
        }

        // PUT /api/orders/{id} - Оновити існуюче замовлення
        [HttpPut("{id}")]
        public IActionResult UpdateOrder(int id, UpdateOrderDto updateDto)
        {
            var order = InMemoryStorage.Orders.FirstOrDefault(o => o.Id == id);
            if (order == null)
            {
                return NotFound();
            }

            if (!InMemoryStorage.Customers.Any(c => c.Id == updateDto.CustomerId))
            {
                return BadRequest($"Клієнта з ID {updateDto.CustomerId} не існує.");
            }
            foreach (var item in updateDto.Items)
            {
                if (!InMemoryStorage.Pastries.Any(p => p.Id == item.PastryId))
                {
                    return BadRequest($"Виробу з ID {item.PastryId} не існує.");
                }
            }

            order.CustomerId = updateDto.CustomerId;
            order.Status = updateDto.Status;
            
            var itemsToDelete = InMemoryStorage.OrderItems.Where(i => i.OrderId == id).ToList();
            foreach (var item in itemsToDelete)
            {
                InMemoryStorage.OrderItems.Remove(item);
            }

            foreach (var itemDto in updateDto.Items)
            {
                var newOrderItem = new OrderItem
                {
                    Id = InMemoryStorage.GetNextOrderItemId(),
                    OrderId = order.Id,
                    PastryId = itemDto.PastryId,
                    Quantity = itemDto.Quantity
                };
                InMemoryStorage.OrderItems.Add(newOrderItem);
            }

            return NoContent();
        }

        // DELETE /api/orders/{id} - Видалити замовлення та його позиції
        [HttpDelete("{id}")]
        public IActionResult DeleteOrder(int id)
        {
            var order = InMemoryStorage.Orders.FirstOrDefault(o => o.Id == id);
            if (order == null)
            {
                return NotFound();
            }

            InMemoryStorage.Orders.Remove(order);
            
            var itemsToDelete = InMemoryStorage.OrderItems.Where(i => i.OrderId == id).ToList();
            foreach (var item in itemsToDelete)
            {
                InMemoryStorage.OrderItems.Remove(item);
            }

            return NoContent();
        }

        // DELETE /api/orders - Видалити ВСІ замовлення
        [HttpDelete]
        public IActionResult DeleteAllOrders()
        {
            // Очищуємо список замовлень
            InMemoryStorage.Orders.Clear();
            // Очищуємо список всіх позицій, оскільки вони не можуть існувати без замовлень
            InMemoryStorage.OrderItems.Clear();

            return Ok(new { message = "All orders and their items have been deleted." });
        }
    }
}