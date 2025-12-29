using System;

namespace Entities.TableModels
{
    public class Order
    {
        public int Id { get; set; }
        public string? CustomerName { get; set; }
        public DateTime OrderDate { get; set; }
        public string? OrderType { get; set; } // Dine-in or Take-away
        public string? Status { get; set; } // Pending, Preparing, Served
        public decimal TotalAmount { get; set; }
        // Add more fields as needed (e.g., list of ordered items)
    }
}
