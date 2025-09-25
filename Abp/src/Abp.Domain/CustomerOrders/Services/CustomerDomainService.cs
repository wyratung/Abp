using Abp.CustomerOrders.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Volo.Abp;
using Volo.Abp.Domain.Services;

namespace Abp.CustomerOrders.Services
{
    public class CustomerDomainService : DomainService
    {
        private readonly ICustomerRepository _customerRepository;

        public CustomerDomainService(ICustomerRepository customerRepository)
        {
            _customerRepository = customerRepository;
        }

        public async Task<bool> IsEmailUniqueAsync(string email, Guid? excludeId = null)
        {
            var existingCustomer = await _customerRepository.FindByEmailAsync(email);
            return existingCustomer == null || (excludeId.HasValue && existingCustomer.Id == excludeId.Value);
        }

        public async Task ValidateCustomerCreationAsync(string email)
        {
            if (!await IsEmailUniqueAsync(email))
            {
                throw new BusinessException("Customer with this email already exists");
            }
        }
    }
}
