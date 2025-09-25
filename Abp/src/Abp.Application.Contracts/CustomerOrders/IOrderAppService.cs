using Abp.CustomerOrders.Dtos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Volo.Abp.Application.Dtos;
using Volo.Abp.Application.Services;

namespace Abp.CustomerOrders
{
    public interface IOrderAppService : IApplicationService
    {
        Task<OrderDto> GetAsync(Guid id);
        Task<PagedResultDto<OrderDto>> GetListAsync(PagedAndSortedResultRequestDto input);
        Task<OrderDto> CreateAsync(CreateOrderDto input);
        Task<OrderDto> UpdateAsync(Guid id, UpdateOrderDto input);
        Task DeleteAsync(Guid id);
        Task<List<OrderDto>> GetOrdersByCustomerAsync(Guid customerId);
        Task<PagedResultDto<OrderDto>> GetOrdersByStatusAsync(OrderStatus status, PagedAndSortedResultRequestDto input);
        Task ConfirmOrderAsync(Guid id);
        Task ShipOrderAsync(Guid id);
        Task DeliverOrderAsync(Guid id);
        Task CancelOrderAsync(Guid id);
    }
}
