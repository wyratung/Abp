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
    public class EfCoreCustomerRepository : EfCoreRepository<AbpDbContext, Customer, Guid>, ICustomerRepository
    {
        public EfCoreCustomerRepository(IDbContextProvider<AbpDbContext> dbContextProvider)
            : base(dbContextProvider)
        {
        }

        public async Task<Customer> GetWithOrdersAsync(Guid id)
        {
            var dbContext = await GetDbContextAsync();
            var customer = await dbContext.Set<Customer>()
                .FirstOrDefaultAsync(x => x.Id == id);

            if (customer != null)
            {
                // Load orders separately để maintain association pattern
                var orders = await dbContext.Set<Order>()
                    .Where(x => x.CustomerId == id)
                    .ToListAsync();
            }

            return customer;
        }

        public async Task<Customer> FindByEmailAsync(string email)
        {
            var dbContext = await GetDbContextAsync();
            return await dbContext.Set<Customer>()
                .FirstOrDefaultAsync(x => x.Email == email);
        }

        public async Task<List<Customer>> GetActiveCustomersAsync()
        {
            var dbContext = await GetDbContextAsync();
            return await dbContext.Set<Customer>()
                .Where(x => x.IsActive)
                .ToListAsync();
        }

        public async Task<List<Customer>> GetCustomersWithOrdersAsync()
        {
            var dbContext = await GetDbContextAsync();
            var customerIdsWithOrders = await dbContext.Set<Order>()
                .Select(x => x.CustomerId)
                .Distinct()
                .ToListAsync();

            return await dbContext.Set<Customer>()
                .Where(x => customerIdsWithOrders.Contains(x.Id))
                .ToListAsync();
        }
    }
}
