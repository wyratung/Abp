using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Volo.Abp.Domain.Entities.Events.Distributed;

namespace Abp.CustomerOrders.Events
{
    [Serializable]
    public class CustomerActivatedEvent : EtoBase
    {
        public Guid CustomerId { get; set; }
    }

    [Serializable]
    public class CustomerDeactivatedEvent : EtoBase
    {
        public Guid CustomerId { get; set; }
    }

    [Serializable]
    public class OrderCreatedEvent : EtoBase
    {
        public Guid OrderId { get; set; }
        public Guid CustomerId { get; set; }
    }
}
