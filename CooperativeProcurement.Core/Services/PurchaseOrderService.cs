using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using CooperativeProcurement.Core.Interfaces;
using CooperativeProcurement.Core.Models;

namespace CooperativeProcurement.Core.Services
{
    public class PurchaseOrderService
    {
        private readonly IPurchaseOrderRepository _repository;

        // Сюда "прокидывается" наш репозиторий (из проекта Infrastructure)
        public PurchaseOrderService(IPurchaseOrderRepository repository)
        {
            _repository = repository;
        }

        public Task<IEnumerable<PurchaseOrder>> GetAllOrdersAsync() => _repository.GetAllAsync();

        public Task<PurchaseOrder?> GetOrderByIdAsync(Guid id) => _repository.GetByIdAsync(id);

        public async Task CreateOrderAsync(PurchaseOrder order)
        {
            if (order.Items == null || order.Items.Count == 0)
            {
                throw new Exception("Заказ не может быть пустым!");
            }

            order.Status = OrderStatus.Created;
            await _repository.AddAsync(order);
        }
    }
}