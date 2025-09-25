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
    [Route("api/customers")]
    public class CustomerController : AbpControllerBase
    {
        private readonly ICustomerAppService _customerAppService;

        public CustomerController(ICustomerAppService customerAppService)
        {
            _customerAppService = customerAppService;
        }

        [HttpGet]
        public async Task<PagedResultDto<CustomerDto>> GetListAsync([FromQuery] PagedAndSortedResultRequestDto input)
        {
            return await _customerAppService.GetListAsync(input);
        }

        [HttpGet("{id}")]
        public async Task<CustomerDto> GetAsync(Guid id)
        {
            return await _customerAppService.GetAsync(id);
        }

        [HttpGet("{id}/with-orders")]
        public async Task<CustomerWithOrdersDto> GetWithOrdersAsync(Guid id)
        {
            return await _customerAppService.GetWithOrdersAsync(id);
        }

        [HttpGet("active")]
        public async Task<PagedResultDto<CustomerDto>> GetActiveCustomersAsync([FromQuery] PagedAndSortedResultRequestDto input)
        {
            return await _customerAppService.GetActiveCustomersAsync(input);
        }

        [HttpGet("with-orders")]
        public async Task<List<CustomerDto>> GetCustomersWithOrdersAsync()
        {
            return await _customerAppService.GetCustomersWithOrdersAsync();
        }

        [HttpPost]
        public async Task<CustomerDto> CreateAsync([FromBody] CreateUpdateCustomerDto input)
        {
            return await _customerAppService.CreateAsync(input);
        }

        [HttpPut("{id}")]
        public async Task<CustomerDto> UpdateAsync(Guid id, [FromBody] CreateUpdateCustomerDto input)
        {
            return await _customerAppService.UpdateAsync(id, input);
        }

        [HttpDelete("{id}")]
        public async Task DeleteAsync(Guid id)
        {
            await _customerAppService.DeleteAsync(id);
        }

        [HttpPost("{id}/activate")]
        public async Task ActivateAsync(Guid id)
        {
            await _customerAppService.ActivateAsync(id);
        }

        [HttpPost("{id}/deactivate")]
        public async Task DeactivateAsync(Guid id)
        {
            await _customerAppService.DeactivateAsync(id);
        }
    }
}
