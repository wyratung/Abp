using Abp.CustomerOrders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Volo.Abp.Data;
using Volo.Abp.DependencyInjection;
using Volo.Abp.Domain.Repositories;
using Volo.Abp.Uow;

namespace Abp.DataSeeder
{
    public class CustomerOrdersDataSeeder : IDataSeedContributor, ITransientDependency
    {
        private readonly IRepository<Customer, Guid> _customerRepository;
        private readonly IRepository<Order, Guid> _orderRepository;

        public CustomerOrdersDataSeeder(
            IRepository<Customer, Guid> customerRepository,
            IRepository<Order, Guid> orderRepository)
        {
            _customerRepository = customerRepository;
            _orderRepository = orderRepository;
        }

        public async Task SeedAsync(DataSeedContext context)
        {
            if (await _customerRepository.GetCountAsync() > 0)
            {
                return;
            }

            // Seed Customers
            var customer1 = new Customer(
                Guid.Parse("1a2b3c4d-5e6f-7a8b-9c0d-1e2f3a4b5c6d"),
                "John Doe",
                "john.doe@email.com",
                "123 Main Street, New York"
            );

            var customer2 = new Customer(
                Guid.Parse("2a3b4c5d-6e7f-8a9b-0c1d-2e3f4a5b6c7d"),
                "Jane Smith",
                "jane.smith@email.com",
                "456 Oak Avenue, Los Angeles"
            );

            var customer3 = new Customer(
                Guid.Parse("3a4b5c6d-7e8f-9a0b-1c2d-3e4f5a6b7c8d"),
                "Bob Johnson",
                "bob.johnson@email.com",
                "789 Pine Road, Chicago"
            );

            await _customerRepository.InsertManyAsync(new[] { customer1, customer2, customer3 });

            // Seed Orders
            var orders = new[]
            {
                new Order(Guid.NewGuid(), customer1.Id, "ORD-001", "Laptop Dell XPS", 1, 1500.00m),
                new Order(Guid.NewGuid(), customer1.Id, "ORD-002", "Mouse Logitech", 2, 25.00m),
                new Order(Guid.NewGuid(), customer2.Id, "ORD-003", "iPhone 14", 1, 999.00m),
                new Order(Guid.NewGuid(), customer2.Id, "ORD-004", "iPad Pro", 1, 1200.00m),
                new Order(Guid.NewGuid(), customer3.Id, "ORD-005", "Samsung Monitor", 2, 300.00m),
            };

            await _orderRepository.InsertManyAsync(orders);
        }
    }
}
