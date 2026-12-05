using System;
using System.Collections.Generic;

namespace CooperativeProcurement.Core.Models
{
    public class PurchaseOrder
    {
        public Guid Id { get; set; } = Guid.NewGuid(); // Уникальный номер заказа
        public string CustomerName { get; set; } = string.Empty; // Кто заказал
        public List<OrderItem> Items { get; set; } = new List<OrderItem>(); // Список товаров
        public OrderStatus Status { get; set; } = OrderStatus.Created; // Статус
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow; // Дата создания
    }
}