using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Volo.Abp;
using Volo.Abp.Domain.Entities.Auditing;

namespace Abp.CustomerOrders
{
    public class Order : FullAuditedEntity<Guid>
    {
        public Guid CustomerId { get; private set; }
        public string OrderNumber { get; private set; }
        public string ProductName { get; private set; }
        public int Quantity { get; private set; }
        public decimal UnitPrice { get; private set; }
        public decimal TotalAmount { get; private set; }
        public OrderStatus Status { get; private set; }
        public DateTime OrderDate { get; private set; }

        protected Order() { }

        public Order(Guid id, Guid customerId, string orderNumber, string productName, int quantity, decimal unitPrice) : base(id)
        {
            CustomerId = customerId;
            SetOrderNumber(orderNumber);
            SetProductName(productName);
            SetQuantity(quantity);
            SetUnitPrice(unitPrice);
            Status = OrderStatus.Pending;
            OrderDate = DateTime.UtcNow;
            CalculateTotalAmount();
        }

        public void SetOrderNumber(string orderNumber)
        {
            OrderNumber = Check.NotNullOrWhiteSpace(orderNumber, nameof(orderNumber), CustomerOrdersConsts.MaxOrderNumberLength);
        }

        public void SetProductName(string productName)
        {
            ProductName = Check.NotNullOrWhiteSpace(productName, nameof(productName), CustomerOrdersConsts.MaxProductNameLength);
        }

        public void SetQuantity(int quantity)
        {
            if (quantity <= 0)
                throw new ArgumentException("Quantity must be greater than zero");

            Quantity = quantity;
            CalculateTotalAmount();
        }

        public void SetUnitPrice(decimal unitPrice)
        {
            if (unitPrice < 0)
                throw new ArgumentException("Unit price cannot be negative");

            UnitPrice = unitPrice;
            CalculateTotalAmount();
        }

        private void CalculateTotalAmount()
        {
            TotalAmount = Quantity * UnitPrice;
        }

        public void MarkAsConfirmed()
        {
            Status = OrderStatus.Confirmed;
        }

        public void MarkAsShipped()
        {
            if (Status != OrderStatus.Confirmed)
                throw new BusinessException("Only confirmed orders can be shipped");

            Status = OrderStatus.Shipped;
        }

        public void MarkAsDelivered()
        {
            if (Status != OrderStatus.Shipped)
                throw new BusinessException("Only shipped orders can be delivered");

            Status = OrderStatus.Delivered;
        }

        public void Cancel()
        {
            if (Status == OrderStatus.Delivered)
                throw new BusinessException("Cannot cancel delivered order");

            Status = OrderStatus.Cancelled;
        }
    }
}
