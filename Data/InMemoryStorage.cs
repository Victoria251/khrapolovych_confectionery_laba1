using ConfectioneryApi.Models;
using System;
using System.Collections.Generic;

namespace ConfectioneryApi.Data
{
    public static class InMemoryStorage
    {
        // "Таблиця" для клієнтів
        public static readonly List<Customer> Customers = new();
        // "Таблиця" для кондитерських виробів
        public static readonly List<Pastry> Pastries = new();
        // "Таблиця" для замовлень
        public static readonly List<Order> Orders = new();
        // "Таблиця" для позицій у замовленнях
        public static readonly List<OrderItem> OrderItems = new();

        private static int _nextCustomerId = 1;
        private static int _nextPastryId = 1;
        private static int _nextOrderId = 1;
        private static int _nextOrderItemId = 1;

        // Ініціалізація початковими даними
        static InMemoryStorage()
        {
            // Початкові клієнти
            Customers.Add(new Customer { Id = GetNextCustomerId(), Name = "Анна Дмитренко", Phone = "+380991234567" });
            Customers.Add(new Customer { Id = GetNextCustomerId(), Name = "Надія Сидоренко", Phone = "+380677654321" });

            // Початкові вироби
            Pastries.Add(new Pastry { Id = GetNextPastryId(), Name = "Еклер з ваніллю", Price = 65.50m });
            Pastries.Add(new Pastry { Id = GetNextPastryId(), Name = "Шоколадний торт", Price = 320.00m });
            
            // Початкове тестове замовлення
            var orderId = GetNextOrderId();
            Orders.Add(new Order { Id = orderId, CustomerId = 1, Status = "Виконано", OrderTime = DateTime.UtcNow.AddDays(-1) });
            OrderItems.Add(new OrderItem { Id = GetNextOrderItemId(), OrderId = orderId, PastryId = 2, Quantity = 1 });
            OrderItems.Add(new OrderItem { Id = GetNextOrderItemId(), OrderId = orderId, PastryId = 1, Quantity = 2 });
        }

        // Методи для генерації нових ID
        public static int GetNextCustomerId() => _nextCustomerId++;
        public static int GetNextPastryId() => _nextPastryId++;
        public static int GetNextOrderId() => _nextOrderId++;
        public static int GetNextOrderItemId() => _nextOrderItemId++;
    }
}