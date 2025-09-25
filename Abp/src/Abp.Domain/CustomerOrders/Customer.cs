using Abp.CustomerOrders.Events;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Volo.Abp;
using Volo.Abp.Domain.Entities.Auditing;

namespace Abp.CustomerOrders
{
    public class Customer : FullAuditedAggregateRoot<Guid>
    {
        public string Name { get; private set; }
        public string Email { get; private set; }
        public string Address { get; private set; }
        public bool IsActive { get; private set; }

       
        private readonly List<Order> _orders = new List<Order>();

        protected Customer() { }

        public Customer(Guid id, string name, string email, string address) : base(id)
        {
            SetName(name);
            SetEmail(email);
            SetAddress(address);
            IsActive = true;
        }

        public void SetName(string name)
        {
            Name = Check.NotNullOrWhiteSpace(name, nameof(name), CustomerOrdersConsts.MaxNameLength);
        }

        public void SetEmail(string email)
        {
            Email = Check.NotNullOrWhiteSpace(email, nameof(email), CustomerOrdersConsts.MaxEmailLength);
        }

        public void SetAddress(string address)
        {
            Address = Check.NotNullOrWhiteSpace(address, nameof(address), CustomerOrdersConsts.MaxAddressLength);
        }

        public void Activate()
        {
            IsActive = true;
            AddLocalEvent(new CustomerActivatedEvent { CustomerId = Id });
        }

        public void Deactivate()
        {
            IsActive = false;
            AddLocalEvent(new CustomerDeactivatedEvent { CustomerId = Id });
        }

        // Business logic for orders
        public Order CreateOrder(Guid orderId, string orderNumber, string productName, int quantity, decimal unitPrice)
        {
            if (!IsActive)
                throw new BusinessException("Cannot create order for inactive customer");

            var order = new Order(orderId, Id, orderNumber, productName, quantity, unitPrice);
            _orders.Add(order);

            AddLocalEvent(new OrderCreatedEvent { OrderId = orderId, CustomerId = Id });

            return order;
        }

        public IReadOnlyList<Order> GetOrders()
        {
            return _orders.AsReadOnly();
        }

        public int GetOrderCount()
        {
            return _orders.Count;
        }

        public decimal GetTotalOrderValue()
        {
            return _orders.Sum(o => o.TotalAmount);
        }
    }
}
