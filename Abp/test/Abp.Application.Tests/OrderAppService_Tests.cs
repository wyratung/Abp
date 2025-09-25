using Abp.CustomerOrders;
using Abp.CustomerOrders.Dtos;
using Shouldly;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Volo.Abp;
using Volo.Abp.Application.Dtos;
using Volo.Abp.Modularity;
using Xunit;

namespace Abp
{
    public abstract class OrderAppService_Tests<TStartupModule> : AbpApplicationTestBase<TStartupModule>
     where TStartupModule : IAbpModule
    {
        private readonly IOrderAppService _orderAppService;
        private readonly ICustomerAppService _customerAppService;

        protected OrderAppService_Tests()
        {
            _orderAppService = GetRequiredService<IOrderAppService>();
            _customerAppService = GetRequiredService<ICustomerAppService>();
        }

        [Fact]
        public async Task Should_Create_Order()
        {
            // Arrange - Get existing customer
            var customers = await _customerAppService.GetListAsync(new PagedAndSortedResultRequestDto());
            var customer = customers.Items.First();

            var input = new CreateOrderDto
            {
                CustomerId = customer.Id,
                OrderNumber = "TEST-ORD-001",
                ProductName = "Test Product",
                Quantity = 2,
                UnitPrice = 50.00m
            };

            // Act
            var result = await _orderAppService.CreateAsync(input);

            // Assert
            result.ShouldNotBeNull();
            result.CustomerId.ShouldBe(input.CustomerId);
            result.OrderNumber.ShouldBe(input.OrderNumber);
            result.ProductName.ShouldBe(input.ProductName);
            result.Quantity.ShouldBe(input.Quantity);
            result.UnitPrice.ShouldBe(input.UnitPrice);
            result.TotalAmount.ShouldBe(100.00m);
            result.Status.ShouldBe(OrderStatus.Pending);
        }

        [Fact]
        public async Task Should_Update_Order_Status()
        {
            // Arrange - Create order
            var customers = await _customerAppService.GetListAsync(new PagedAndSortedResultRequestDto());
            var customer = customers.Items.First();

            var input = new CreateOrderDto
            {
                CustomerId = customer.Id,
                OrderNumber = "STATUS-TEST-001",
                ProductName = "Status Test Product",
                Quantity = 1,
                UnitPrice = 100.00m
            };

            var order = await _orderAppService.CreateAsync(input);

            // Act & Assert - Confirm
            await _orderAppService.ConfirmOrderAsync(order.Id);
            var confirmedOrder = await _orderAppService.GetAsync(order.Id);
            confirmedOrder.Status.ShouldBe(OrderStatus.Confirmed);

            // Act & Assert - Ship
            await _orderAppService.ShipOrderAsync(order.Id);
            var shippedOrder = await _orderAppService.GetAsync(order.Id);
            shippedOrder.Status.ShouldBe(OrderStatus.Shipped);

            // Act & Assert - Deliver
            await _orderAppService.DeliverOrderAsync(order.Id);
            var deliveredOrder = await _orderAppService.GetAsync(order.Id);
            deliveredOrder.Status.ShouldBe(OrderStatus.Delivered);
        }

        [Fact]
        public async Task Should_Get_Orders_By_Customer()
        {
            // Arrange - Get customer with orders
            var customers = await _customerAppService.GetListAsync(new PagedAndSortedResultRequestDto());
            var customer = customers.Items.First();

            // Act
            var result = await _orderAppService.GetOrdersByCustomerAsync(customer.Id);

            // Assert
            result.ShouldNotBeNull();
            result.ShouldNotBeEmpty();
            result.All(o => o.CustomerId == customer.Id).ShouldBeTrue();
        }

        [Fact]
        public async Task Should_Not_Create_Order_With_Duplicate_OrderNumber()
        {
            // Arrange
            var customers = await _customerAppService.GetListAsync(new PagedAndSortedResultRequestDto());
            var customer = customers.Items.First();

            var input1 = new CreateOrderDto
            {
                CustomerId = customer.Id,
                OrderNumber = "DUPLICATE-001",
                ProductName = "Product 1",
                Quantity = 1,
                UnitPrice = 50.00m
            };

            var input2 = new CreateOrderDto
            {
                CustomerId = customer.Id,
                OrderNumber = "DUPLICATE-001",
                ProductName = "Product 2",
                Quantity = 1,
                UnitPrice = 60.00m
            };

            // Act
            await _orderAppService.CreateAsync(input1);

            // Assert
            await Should.ThrowAsync<BusinessException>(async () =>
            {
                await _orderAppService.CreateAsync(input2);
            });
        }

        [Fact]
        public async Task Should_Not_Create_Order_For_Inactive_Customer()
        {
            // Arrange - Create and deactivate customer
            var customerInput = new CreateUpdateCustomerDto
            {
                Name = "Inactive Customer",
                Email = "inactive@test.com",
                Address = "Test Address"
            };
            var customer = await _customerAppService.CreateAsync(customerInput);
            await _customerAppService.DeactivateAsync(customer.Id);

            var orderInput = new CreateOrderDto
            {
                CustomerId = customer.Id,
                OrderNumber = "INACTIVE-001",
                ProductName = "Test Product",
                Quantity = 1,
                UnitPrice = 50.00m
            };

            // Act & Assert
            await Should.ThrowAsync<BusinessException>(async () =>
            {
                await _orderAppService.CreateAsync(orderInput);
            });
        }
    }
}
