using Abp.CustomerOrders.Repositories;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Volo.Abp.BackgroundJobs;
using Volo.Abp.DependencyInjection;
using Volo.Abp.Uow;

namespace Abp.CustomerOrders.Jobs
{
    public class ProcessOrderJob : AsyncBackgroundJob<ProcessOrderJobArgs>, ITransientDependency
    {
        private readonly IOrderRepository _orderRepository;
        private readonly ICustomerRepository _customerRepository;
        private readonly ILogger<ProcessOrderJob> _logger;

        public ProcessOrderJob(
            IOrderRepository orderRepository,
            ICustomerRepository customerRepository,
            ILogger<ProcessOrderJob> logger)
        {
            _orderRepository = orderRepository;
            _customerRepository = customerRepository;
            _logger = logger;
        }

        [UnitOfWork]
        public override async Task ExecuteAsync(ProcessOrderJobArgs args)
        {
            _logger.LogInformation($"Processing order {args.OrderId}");

            var order = await _orderRepository.FindAsync(args.OrderId);
            if (order == null)
            {
                _logger.LogWarning($"Order {args.OrderId} not found");
                return;
            }

            var customer = await _customerRepository.GetAsync(order.CustomerId);

            // Simulate order processing logic
            if (order.Status == OrderStatus.Pending)
            {
                // Auto-confirm orders over $100
                if (order.TotalAmount >= 100)
                {
                    order.MarkAsConfirmed();
                    await _orderRepository.UpdateAsync(order);

                    _logger.LogInformation($"Order {args.OrderId} auto-confirmed (amount: {order.TotalAmount})");
                }
            }

            _logger.LogInformation($"Finished processing order {args.OrderId}");
        }
    }
}
