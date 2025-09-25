using Abp.CustomerOrders;
using Abp.CustomerOrders.Dtos;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Volo.Abp.Application.Dtos;
using Volo.Abp.AspNetCore.Mvc;

namespace Abp.Controllers
{
    [ApiController]
    [Route("api/orders")]
    public class OrderController : AbpControllerBase
    {
        private readonly IOrderAppService _orderAppService;

        public OrderController(IOrderAppService orderAppService)
        {
            _orderAppService = orderAppService;
        }

        [HttpGet]
        public async Task<PagedResultDto<OrderDto>> GetListAsync([FromQuery] PagedAndSortedResultRequestDto input)
        {
            return await _orderAppService.GetListAsync(input);
        }

        [HttpGet("{id}")]
        public async Task<OrderDto> GetAsync(Guid id)
        {
            return await _orderAppService.GetAsync(id);
        }

        [HttpGet("customer/{customerId}")]
        public async Task<List<OrderDto>> GetOrdersByCustomerAsync(Guid customerId)
        {
            return await _orderAppService.GetOrdersByCustomerAsync(customerId);
        }

        [HttpGet("status/{status}")]
        public async Task<PagedResultDto<OrderDto>> GetOrdersByStatusAsync(OrderStatus status, [FromQuery] PagedAndSortedResultRequestDto input)
        {
            return await _orderAppService.GetOrdersByStatusAsync(status, input);
        }

        [HttpPost]
        public async Task<OrderDto> CreateAsync([FromBody] CreateOrderDto input)
        {
            return await _orderAppService.CreateAsync(input);
        }

        [HttpPut("{id}")]
        public async Task<OrderDto> UpdateAsync(Guid id, [FromBody] UpdateOrderDto input)
        {
            return await _orderAppService.UpdateAsync(id, input);
        }

        [HttpDelete("{id}")]
        public async Task DeleteAsync(Guid id)
        {
            await _orderAppService.DeleteAsync(id);
        }

        [HttpPost("{id}/confirm")]
        public async Task ConfirmOrderAsync(Guid id)
        {
            await _orderAppService.ConfirmOrderAsync(id);
        }

        [HttpPost("{id}/ship")]
        public async Task ShipOrderAsync(Guid id)
        {
            await _orderAppService.ShipOrderAsync(id);
        }

        [HttpPost("{id}/deliver")]
        public async Task DeliverOrderAsync(Guid id)
        {
            await _orderAppService.DeliverOrderAsync(id);
        }

        [HttpPost("{id}/cancel")]
        public async Task CancelOrderAsync(Guid id)
        {
            await _orderAppService.CancelOrderAsync(id);
        }
    }
}
