using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Volo.Abp.Domain.Repositories;

namespace Abp.CustomerOrders.Repositories
{
    public interface ICustomerRepository : IRepository<Customer, Guid>
    {
        Task<Customer> GetWithOrdersAsync(Guid id);
        Task<Customer> FindByEmailAsync(string email);
        Task<List<Customer>> GetActiveCustomersAsync();
        Task<List<Customer>> GetCustomersWithOrdersAsync();
    }
}
