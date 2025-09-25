using Abp.CustomerOrders.Dtos;
using Abp.CustomerOrders.Jobs;
using Abp.CustomerOrders.Repositories;
using AutoMapper.Internal.Mappers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Volo.Abp;
using Volo.Abp.Application.Dtos;
using Volo.Abp.Application.Services;
using Volo.Abp.BackgroundJobs;
using Volo.Abp.Guids;
using Volo.Abp.Uow;

namespace Abp.CustomerOrders
{
    public class OrderAppService : ApplicationService, IOrderAppService
    {
        private readonly IOrderRepository _orderRepository;
        private readonly ICustomerRepository _customerRepository;
        private readonly IBackgroundJobManager _backgroundJobManager;

        public OrderAppService(
            IOrderRepository orderRepository,
            ICustomerRepository customerRepository,
            IBackgroundJobManager backgroundJobManager)
        {
            _orderRepository = orderRepository;
            _customerRepository = customerRepository;
            _backgroundJobManager = backgroundJobManager;
        }

        public async Task<OrderDto> GetAsync(Guid id)
        {
            var order = await _orderRepository.GetAsync(id);
            var customer = await _customerRepository.GetAsync(order.CustomerId);

            var result = ObjectMapper.Map<Order, OrderDto>(order);
            result.CustomerName = customer.Name;

            return result;
        }

        public async Task<PagedResultDto<OrderDto>> GetListAsync(PagedAndSortedResultRequestDto input)
        {
            var totalCount = await _orderRepository.GetCountAsync();
            var orders = await _orderRepository.GetPagedListAsync(input.SkipCount, input.MaxResultCount, input.Sorting);

            var orderDtos = new List<OrderDto>();
            foreach (var order in orders)
            {
                var customer = await _customerRepository.GetAsync(order.CustomerId);
                var dto = ObjectMapper.Map<Order, OrderDto>(order);
                dto.CustomerName = customer.Name;
                orderDtos.Add(dto);
            }

            return new PagedResultDto<OrderDto>
            {
                TotalCount = totalCount,
                Items = orderDtos
            };
        }

        [UnitOfWork]
        public async Task<OrderDto> CreateAsync(CreateOrderDto input)
        {
            // Validate customer exists and is active
            var customer = await _customerRepository.GetAsync(input.CustomerId);
            if (!customer.IsActive)
            {
                throw new BusinessException("Cannot create order for inactive customer");
            }

            // Check if order number is unique
            var existingOrder = await _orderRepository.FindByOrderNumberAsync(input.OrderNumber);
            if (existingOrder != null)
            {
                throw new BusinessException("Order number already exists");
            }

            var order = new Order(
                GuidGenerator.Create(),
                input.CustomerId,
                input.OrderNumber,
                input.ProductName,
                input.Quantity,
                input.UnitPrice
            );

            await _orderRepository.InsertAsync(order);
            await CurrentUnitOfWork.SaveChangesAsync();

            // Schedule background job for order processing
            await _backgroundJobManager.EnqueueAsync(
                new ProcessOrderJobArgs { OrderId = order.Id },
                delay: TimeSpan.FromMinutes(5)
            );

            var result = ObjectMapper.Map<Order, OrderDto>(order);
            result.CustomerName = customer.Name;

            return result;
        }

        [UnitOfWork]
        public async Task<OrderDto> UpdateAsync(Guid id, UpdateOrderDto input)
        {
            var order = await _orderRepository.GetAsync(id);

            if (order.Status != OrderStatus.Pending)
            {
                throw new BusinessException("Only pending orders can be updated");
            }

            order.SetProductName(input.ProductName);
            order.SetQuantity(input.Quantity);
            order.SetUnitPrice(input.UnitPrice);

            await _orderRepository.UpdateAsync(order);
            await CurrentUnitOfWork.SaveChangesAsync();

            var customer = await _customerRepository.GetAsync(order.CustomerId);
            var result = ObjectMapper.Map<Order, OrderDto>(order);
            result.CustomerName = customer.Name;

            return result;
        }

        [UnitOfWork]
        public async Task DeleteAsync(Guid id)
        {
            var order = await _orderRepository.GetAsync(id);

            if (order.Status != OrderStatus.Pending)
            {
                throw new BusinessException("Only pending orders can be deleted");
            }

            await _orderRepository.DeleteAsync(id);
            await CurrentUnitOfWork.SaveChangesAsync();
        }

        public async Task<List<OrderDto>> GetOrdersByCustomerAsync(Guid customerId)
        {
            var orders = await _orderRepository.GetOrdersByCustomerIdAsync(customerId);
            var customer = await _customerRepository.GetAsync(customerId);

            return orders.Select(order =>
            {
                var dto = ObjectMapper.Map<Order, OrderDto>(order);
                dto.CustomerName = customer.Name;
                return dto;
            }).ToList();
        }

        public async Task<PagedResultDto<OrderDto>> GetOrdersByStatusAsync(OrderStatus status, PagedAndSortedResultRequestDto input)
        {
            var orders = await _orderRepository.GetOrdersByStatusAsync(status);
            var totalCount = orders.Count;

            var pagedOrders = orders
                .Skip(input.SkipCount)
                .Take(input.MaxResultCount)
                .ToList();

            var orderDtos = new List<OrderDto>();
            foreach (var order in pagedOrders)
            {
                var customer = await _customerRepository.GetAsync(order.CustomerId);
                var dto = ObjectMapper.Map<Order, OrderDto>(order);
                dto.CustomerName = customer.Name;
                orderDtos.Add(dto);
            }

            return new PagedResultDto<OrderDto>
            {
                TotalCount = totalCount,
                Items = orderDtos
            };
        }

        [UnitOfWork]
        public async Task ConfirmOrderAsync(Guid id)
        {
            var order = await _orderRepository.GetAsync(id);
            order.MarkAsConfirmed();

            await _orderRepository.UpdateAsync(order);
            await CurrentUnitOfWork.SaveChangesAsync();

            // Schedule shipping notification
            await _backgroundJobManager.EnqueueAsync(
                new SendOrderConfirmationEmailJobArgs { OrderId = id },
                delay: TimeSpan.FromMinutes(1)
            );
        }

        [UnitOfWork]
        public async Task ShipOrderAsync(Guid id)
        {
            var order = await _orderRepository.GetAsync(id);
            order.MarkAsShipped();

            await _orderRepository.UpdateAsync(order);
            await CurrentUnitOfWork.SaveChangesAsync();
        }

        [UnitOfWork]
        public async Task DeliverOrderAsync(Guid id)
        {
            var order = await _orderRepository.GetAsync(id);
            order.MarkAsDelivered();

            await _orderRepository.UpdateAsync(order);
            await CurrentUnitOfWork.SaveChangesAsync();
        }

        [UnitOfWork]
        public async Task CancelOrderAsync(Guid id)
        {
            var order = await _orderRepository.GetAsync(id);
            order.Cancel();

            await _orderRepository.UpdateAsync(order);
            await CurrentUnitOfWork.SaveChangesAsync();
        }
    }
}
