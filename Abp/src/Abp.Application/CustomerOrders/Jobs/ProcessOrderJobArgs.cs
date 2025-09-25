using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Abp.CustomerOrders.Jobs
{
    [Serializable]
    public class ProcessOrderJobArgs
    {
        public Guid OrderId { get; set; }
    }

    [Serializable]
    public class SendOrderConfirmationEmailJobArgs
    {
        public Guid OrderId { get; set; }
    }
}
