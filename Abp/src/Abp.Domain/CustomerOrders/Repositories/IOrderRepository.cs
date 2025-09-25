using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Volo.Abp.Domain.Repositories;

namespace Abp.CustomerOrders.Repositories
{
    public interface IOrderRepository : IRepository<Order, Guid>
    {
        Task<List<Order>> GetOrdersByCustomerIdAsync(Guid customerId);
        Task<List<Order>> GetOrdersByStatusAsync(OrderStatus status);
        Task<List<Order>> GetOrdersByDateRangeAsync(DateTime fromDate, DateTime toDate);
        Task<Order> FindByOrderNumberAsync(string orderNumber);
    }
}
