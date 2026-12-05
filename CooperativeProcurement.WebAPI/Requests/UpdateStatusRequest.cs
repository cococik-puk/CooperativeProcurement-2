using CooperativeProcurement.Core.Models;

namespace CooperativeProcurement.WebAPI.Requests
{
    public class UpdateStatusRequest
    {
        public OrderStatus NewStatus { get; set; }
    }
}