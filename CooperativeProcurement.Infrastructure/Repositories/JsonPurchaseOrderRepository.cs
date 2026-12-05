using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using System.Threading.Tasks;
using CooperativeProcurement.Core.Interfaces;
using CooperativeProcurement.Core.Models;

namespace CooperativeProcurement.Infrastructure.Repositories
{
    public class JsonPurchaseOrderRepository : IPurchaseOrderRepository
    {
        private readonly string _filePath = "orders.json"; // Файл будет создан в папке с программой

        public async Task<IEnumerable<PurchaseOrder>> GetAllAsync()
        {
            if (!File.Exists(_filePath)) return new List<PurchaseOrder>();

            var json = await File.ReadAllTextAsync(_filePath);
            return JsonSerializer.Deserialize<List<PurchaseOrder>>(json) ?? new List<PurchaseOrder>();
        }

        public async Task<PurchaseOrder?> GetByIdAsync(Guid id)
        {
            var orders = await GetAllAsync();
            foreach (var order in orders)
            {
                if (order.Id == id) return order;
            }
            return null;
        }

        public async Task AddAsync(PurchaseOrder order)
        {
            var orders = (List<PurchaseOrder>)await GetAllAsync();
            orders.Add(order);
            await SaveToFileAsync(orders);
        }

        public async Task UpdateAsync(PurchaseOrder order)
        {
            var orders = (List<PurchaseOrder>)await GetAllAsync();
            for (int i = 0; i < orders.Count; i++)
            {
                if (orders[i].Id == order.Id)
                {
                    orders[i] = order;
                    break;
                }
            }
            await SaveToFileAsync(orders);
        }

        private async Task SaveToFileAsync(List<PurchaseOrder> orders)
        {
            var options = new JsonSerializerOptions { WriteIndented = true };
            var json = JsonSerializer.Serialize(orders, options);
            await File.WriteAllTextAsync(_filePath, json);
        }
    }
}