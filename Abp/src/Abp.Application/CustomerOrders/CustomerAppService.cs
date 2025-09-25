using Abp.CustomerOrders.Dtos;
using Abp.CustomerOrders.Repositories;
using Abp.CustomerOrders.Services;
using AutoMapper.Internal.Mappers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Volo.Abp.Application.Dtos;
using Volo.Abp.Application.Services;
using Volo.Abp.Caching;
using Volo.Abp.Domain.Repositories;
using Volo.Abp.Guids;
using Volo.Abp.Uow;

namespace Abp.CustomerOrders
{
    public class CustomerAppService : CrudAppService<Customer, CustomerDto, Guid, PagedAndSortedResultRequestDto, CreateUpdateCustomerDto>, ICustomerAppService
    {
        private readonly ICustomerRepository _customerRepository;
        private readonly IOrderRepository _orderRepository;
        private readonly CustomerDomainService _customerDomainService;
        private readonly IDistributedCache<CustomerDto> _cache;
        private readonly IUnitOfWorkManager _unitOfWorkManager;

        public CustomerAppService(
            IRepository<Customer, Guid> repository,
            ICustomerRepository customerRepository,
            IOrderRepository orderRepository,
            CustomerDomainService customerDomainService,
            IDistributedCache<CustomerDto> cache,
            IUnitOfWorkManager unitOfWorkManager) : base(repository)
        {
            _customerRepository = customerRepository;
            _orderRepository = orderRepository;
            _customerDomainService = customerDomainService;
            _cache = cache;
            _unitOfWorkManager = unitOfWorkManager;
        }

        [UnitOfWork]
        public override async Task<CustomerDto> CreateAsync(CreateUpdateCustomerDto input)
        {
            await _customerDomainService.ValidateCustomerCreationAsync(input.Email);

            var customer = new Customer(
                GuidGenerator.Create(),
                input.Name,
                input.Email,
                input.Address
            );

            await Repository.InsertAsync(customer);
            await CurrentUnitOfWork.SaveChangesAsync();

            var result = ObjectMapper.Map<Customer, CustomerDto>(customer);

            // Cache the result
            await _cache.SetAsync(customer.Id.ToString(), result);

            return result;
        }

        public override async Task<CustomerDto> GetAsync(Guid id)
        {
            // Try to get from cache first
            var cached = await _cache.GetAsync(id.ToString());
            if (cached != null)
            {
                return cached;
            }

            var customer = await _customerRepository.GetAsync(id);
            var orders = await _orderRepository.GetOrdersByCustomerIdAsync(id);

            var result = ObjectMapper.Map<Customer, CustomerDto>(customer);
            result.OrderCount = orders.Count;
            result.TotalOrderValue = orders.Sum(o => o.TotalAmount);

            // Cache the result
            await _cache.SetAsync(id.ToString(), result);

            return result;
        }

        public async Task<CustomerWithOrdersDto> GetWithOrdersAsync(Guid id)
        {
            var customer = await _customerRepository.GetAsync(id);
            var orders = await _orderRepository.GetOrdersByCustomerIdAsync(id);

            var result = ObjectMapper.Map<Customer, CustomerWithOrdersDto>(customer);
            result.Orders = ObjectMapper.Map<List<Order>, List<OrderDto>>(orders);
            result.OrderCount = orders.Count;
            result.TotalOrderValue = orders.Sum(o => o.TotalAmount);

            return result;
        }

        public async Task<PagedResultDto<CustomerDto>> GetActiveCustomersAsync(PagedAndSortedResultRequestDto input)
        {
            var customers = await _customerRepository.GetActiveCustomersAsync();
            var totalCount = customers.Count;

            var pagedCustomers = customers
                .Skip(input.SkipCount)
                .Take(input.MaxResultCount)
                .ToList();

            var customerDtos = new List<CustomerDto>();
            foreach (var customer in pagedCustomers)
            {
                var dto = ObjectMapper.Map<Customer, CustomerDto>(customer);
                var orders = await _orderRepository.GetOrdersByCustomerIdAsync(customer.Id);
                dto.OrderCount = orders.Count;
                dto.TotalOrderValue = orders.Sum(o => o.TotalAmount);
                customerDtos.Add(dto);
            }

            return new PagedResultDto<CustomerDto>
            {
                TotalCount = totalCount,
                Items = customerDtos
            };
        }

        [UnitOfWork]
        public async Task ActivateAsync(Guid id)
        {
            var customer = await _customerRepository.GetAsync(id);
            customer.Activate();

            await Repository.UpdateAsync(customer);
            await CurrentUnitOfWork.SaveChangesAsync();

            // Invalidate cache
            await _cache.RemoveAsync(id.ToString());
        }

        [UnitOfWork]
        public async Task DeactivateAsync(Guid id)
        {
            var customer = await _customerRepository.GetAsync(id);
            customer.Deactivate();

            await Repository.UpdateAsync(customer);
            await CurrentUnitOfWork.SaveChangesAsync();

            // Invalidate cache
            await _cache.RemoveAsync(id.ToString());
        }

        public async Task<List<CustomerDto>> GetCustomersWithOrdersAsync()
        {
            var customers = await _customerRepository.GetCustomersWithOrdersAsync();
            var result = new List<CustomerDto>();

            foreach (var customer in customers)
            {
                var dto = ObjectMapper.Map<Customer, CustomerDto>(customer);
                var orders = await _orderRepository.GetOrdersByCustomerIdAsync(customer.Id);
                dto.OrderCount = orders.Count;
                dto.TotalOrderValue = orders.Sum(o => o.TotalAmount);
                result.Add(dto);
            }

            return result;
        }

        public override async Task<CustomerDto> UpdateAsync(Guid id, CreateUpdateCustomerDto input)
        {
            var customer = await _customerRepository.GetAsync(id);

            if (customer.Email != input.Email)
            {
                await _customerDomainService.ValidateCustomerCreationAsync(input.Email);
            }

            customer.SetName(input.Name);
            customer.SetEmail(input.Email);
            customer.SetAddress(input.Address);

            await Repository.UpdateAsync(customer);

            // Invalidate cache
            await _cache.RemoveAsync(id.ToString());

            return ObjectMapper.Map<Customer, CustomerDto>(customer);
        }

        public override async Task DeleteAsync(Guid id)
        {
            await Repository.DeleteAsync(id);

            // Invalidate cache
            await _cache.RemoveAsync(id.ToString());
        }
    }
}
