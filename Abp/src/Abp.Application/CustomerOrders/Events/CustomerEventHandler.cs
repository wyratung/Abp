using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Volo.Abp.DependencyInjection;
using Volo.Abp.EventBus.Distributed;

namespace Abp.CustomerOrders.Events
{
    public class CustomerEventHandler :
        IDistributedEventHandler<CustomerActivatedEvent>,
        IDistributedEventHandler<CustomerDeactivatedEvent>,
        IDistributedEventHandler<OrderCreatedEvent>,
        ITransientDependency
    {
        private readonly ILogger<CustomerEventHandler> _logger;

        public CustomerEventHandler(ILogger<CustomerEventHandler> logger)
        {
            _logger = logger;
        }

        public async Task HandleEventAsync(CustomerActivatedEvent eventData)
        {
            _logger.LogInformation($"Customer {eventData.CustomerId} activated");

            // Add business logic like sending welcome email, updating analytics, etc.
            await Task.CompletedTask;
        }

        public async Task HandleEventAsync(CustomerDeactivatedEvent eventData)
        {
            _logger.LogInformation($"Customer {eventData.CustomerId} deactivated");

            // Add business logic like archiving data, sending notification, etc.
            await Task.CompletedTask;
        }

        public async Task HandleEventAsync(OrderCreatedEvent eventData)
        {
            _logger.LogInformation($"Order created for customer {eventData.CustomerId}");

            // Add business logic like updating customer statistics, sending notifications, etc.
            await Task.CompletedTask;
        }
    }
}
