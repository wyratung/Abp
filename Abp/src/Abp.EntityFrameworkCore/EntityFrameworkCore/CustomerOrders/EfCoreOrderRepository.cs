using Abp.CustomerOrders;
using Abp.CustomerOrders.Repositories;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Volo.Abp.Domain.Repositories.EntityFrameworkCore;
using Volo.Abp.EntityFrameworkCore;

namespace Abp.EntityFrameworkCore.CustomerOrders
{
    public class EfCoreOrderRepository : EfCoreRepository<AbpDbContext, Order, Guid>, IOrderRepository
    {
        public EfCoreOrderRepository(IDbContextProvider<AbpDbContext> dbContextProvider)
            : base(dbContextProvider)
        {
        }

        public async Task<List<Order>> GetOrdersByCustomerIdAsync(Guid customerId)
        {
            var dbContext = await GetDbContextAsync();
            return await dbContext.Set<Order>()
                .Where(x => x.CustomerId == customerId)
                .OrderByDescending(x => x.OrderDate)
                .ToListAsync();
        }

        public async Task<List<Order>> GetOrdersByStatusAsync(OrderStatus status)
        {
            var dbContext = await GetDbContextAsync();
            return await dbContext.Set<Order>()
                .Where(x => x.Status == status)
                .ToListAsync();
        }

        public async Task<List<Order>> GetOrdersByDateRangeAsync(DateTime fromDate, DateTime toDate)
        {
            var dbContext = await GetDbContextAsync();
            return await dbContext.Set<Order>()
                .Where(x => x.OrderDate >= fromDate && x.OrderDate <= toDate)
                .ToListAsync();
        }

        public async Task<Order> FindByOrderNumberAsync(string orderNumber)
        {
            var dbContext = await GetDbContextAsync();
            return await dbContext.Set<Order>()
                .FirstOrDefaultAsync(x => x.OrderNumber == orderNumber);
        }
    }
}
