using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Volo.Abp.Application.Dtos;

namespace Abp.CustomerOrders.Dtos
{
    public class CustomerDto : FullAuditedEntityDto<Guid>
    {
        public string Name { get; set; }
        public string Email { get; set; }
        public string Address { get; set; }
        public bool IsActive { get; set; }
        public int OrderCount { get; set; }
        public decimal TotalOrderValue { get; set; }
    }

    public class CreateUpdateCustomerDto
    {
        [Required]
        [StringLength(CustomerOrdersConsts.MaxNameLength)]
        public string Name { get; set; }

        [Required]
        [EmailAddress]
        [StringLength(CustomerOrdersConsts.MaxEmailLength)]
        public string Email { get; set; }

        [StringLength(CustomerOrdersConsts.MaxAddressLength)]
        public string Address { get; set; }
    }

    public class CustomerWithOrdersDto : CustomerDto
    {
        public List<OrderDto> Orders { get; set; } = new List<OrderDto>();
    }
}
