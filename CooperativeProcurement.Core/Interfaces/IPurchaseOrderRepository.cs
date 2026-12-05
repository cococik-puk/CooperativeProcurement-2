using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using CooperativeProcurement.Core.Models;

namespace CooperativeProcurement.Core.Interfaces
{
    public interface IPurchaseOrderRepository
    {
        Task<IEnumerable<PurchaseOrder>> GetAllAsync(); // Получить все заказы
        Task<PurchaseOrder?> GetByIdAsync(Guid id); // Найти заказ по ID
        Task AddAsync(PurchaseOrder order); // Добавить новый
        Task UpdateAsync(PurchaseOrder order); // Обновить старый
    }
}