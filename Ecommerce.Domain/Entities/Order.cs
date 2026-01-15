using System;
using System.Collections.Generic;

namespace Ecommerce.Domain.Entities
{
    public class Order
    {
        public int Id { get; set; }
        public string OrderNumber { get; set; }
        public DateTime OrderDate { get; set; }
        public decimal TotalAmount { get; set; }
        public OrderStatus Status { get; set; }

        // --- EKSİK OLAN KISIM BURASI ---
        public string UserId { get; set; } // Siparişi kim verdi? (Identity User Id)
        // -------------------------------

        public ICollection<OrderItem> OrderItems { get; set; } = new List<OrderItem>();
    }

    public enum OrderStatus
    {
        Pending,
        Approved,
        Shipped,
        Cancelled
    }
}