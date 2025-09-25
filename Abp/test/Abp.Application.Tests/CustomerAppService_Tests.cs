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
    public abstract class CustomerAppService_Tests<TStartupModule> : AbpApplicationTestBase<TStartupModule>
     where TStartupModule : IAbpModule
    {
        private readonly ICustomerAppService _customerAppService;

        protected CustomerAppService_Tests()
        {
            _customerAppService = GetRequiredService<ICustomerAppService>();
        }

        [Fact]
        public async Task Should_Create_Customer()
        {
            // Arrange
            var input = new CreateUpdateCustomerDto
            {
                Name = "Test Customer",
                Email = "test@test.com",
                Address = "Test Address"
            };

            // Act
            var result = await _customerAppService.CreateAsync(input);

            // Assert
            result.ShouldNotBeNull();
            result.Name.ShouldBe(input.Name);
            result.Email.ShouldBe(input.Email);
            result.Address.ShouldBe(input.Address);
            result.IsActive.ShouldBeTrue();
        }

        [Fact]
        public async Task Should_Get_Customer_List()
        {
            // Act
            var result = await _customerAppService.GetListAsync(new PagedAndSortedResultRequestDto());

            // Assert
            result.ShouldNotBeNull();
            result.Items.ShouldNotBeEmpty();
        }

        [Fact]
        public async Task Should_Get_Customer_With_Orders()
        {
            // Arrange - Get seeded customer
            var customers = await _customerAppService.GetListAsync(new PagedAndSortedResultRequestDto());
            var customer = customers.Items[0];

            // Act
            var result = await _customerAppService.GetWithOrdersAsync(customer.Id);

            // Assert
            result.ShouldNotBeNull();
            result.Id.ShouldBe(customer.Id);
            result.Orders.ShouldNotBeNull();
        }

        [Fact]
        public async Task Should_Activate_Deactivate_Customer()
        {
            // Arrange - Create customer
            var input = new CreateUpdateCustomerDto
            {
                Name = "Test Customer",
                Email = "activation.test@test.com",
                Address = "Test Address"
            };
            var customer = await _customerAppService.CreateAsync(input);

            // Act & Assert - Deactivate
            await _customerAppService.DeactivateAsync(customer.Id);
            var deactivatedCustomer = await _customerAppService.GetAsync(customer.Id);
            deactivatedCustomer.IsActive.ShouldBeFalse();

            // Act & Assert - Activate
            await _customerAppService.ActivateAsync(customer.Id);
            var activatedCustomer = await _customerAppService.GetAsync(customer.Id);
            activatedCustomer.IsActive.ShouldBeTrue();
        }

        [Fact]
        public async Task Should_Not_Create_Customer_With_Duplicate_Email()
        {
            // Arrange
            var input1 = new CreateUpdateCustomerDto
            {
                Name = "Test Customer 1",
                Email = "duplicate@test.com",
                Address = "Test Address 1"
            };
            var input2 = new CreateUpdateCustomerDto
            {
                Name = "Test Customer 2",
                Email = "duplicate@test.com",
                Address = "Test Address 2"
            };

            // Act
            await _customerAppService.CreateAsync(input1);

            // Assert
            await Should.ThrowAsync<BusinessException>(async () =>
            {
                await _customerAppService.CreateAsync(input2);
            });
        }
    }
    //why all method abote can't show in Test Explorer?


}
