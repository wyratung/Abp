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
    public interface ICustomerAppService : ICrudAppService<CustomerDto, Guid, PagedAndSortedResultRequestDto, CreateUpdateCustomerDto>
    {
        Task<CustomerWithOrdersDto> GetWithOrdersAsync(Guid id);
        Task<PagedResultDto<CustomerDto>> GetActiveCustomersAsync(PagedAndSortedResultRequestDto input);
        Task ActivateAsync(Guid id);
        Task DeactivateAsync(Guid id);
        Task<List<CustomerDto>> GetCustomersWithOrdersAsync();
    }
}
