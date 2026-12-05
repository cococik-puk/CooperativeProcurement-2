using Microsoft.AspNetCore.Mvc;
using System;
using System.Threading.Tasks;
using CooperativeProcurement.Core.Models;
using CooperativeProcurement.Core.Services;
using CooperativeProcurement.WebAPI.Requests;

namespace CooperativeProcurement.WebAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PurchaseOrdersController : ControllerBase
    {
        private readonly PurchaseOrderService _service;

        // В ASP.NET Core сервисы передаются через конструктор. 
        // Пока оставим так (настройку DI мы сделаем в Program.cs).
        public PurchaseOrdersController(PurchaseOrderService service)
        {
            _service = service;
        }

        // GET: api/PurchaseOrders
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var orders = await _service.GetAllOrdersAsync();
            return Ok(orders);
        }

        // GET: api/PurchaseOrders/{id}
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(Guid id)
        {
            var order = await _service.GetOrderByIdAsync(id);
            if (order == null) return NotFound();
            return Ok(order);
        }

        // POST: api/PurchaseOrders
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateOrderRequest request)
        {
            var order = new PurchaseOrder
            {
                CustomerName = request.CustomerName,
                Items = request.Items
            };

            await _service.CreateOrderAsync(order);
            return Ok(order); // Возвращаем созданный заказ с его ID
        }
    }
}