using System.Collections.Generic;
using CooperativeProcurement.Core.Models;

namespace CooperativeProcurement.WebAPI.Requests
{
    public class CreateOrderRequest
    {
        public string CustomerName { get; set; } = string.Empty;
        public List<OrderItem> Items { get; set; } = new List<OrderItem>();
    }
}