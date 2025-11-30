using System;
using System.Collections.Generic;

namespace OrderService.Models
{
    public class Order
    {
        public Guid Id { get; set; }
        public DateTime CreatedAt { get; set; }
        public Guid CustomerId { get; set; }         // ✅ adicionado
        public string Status { get; set; } = "Pending"; // ✅ adicionado
        public List<OrderItem> Items { get; set; } = new();
    }
}
