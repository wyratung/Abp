using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;
using Volo.Abp.Specifications;

namespace Abp.CustomerOrders.Specifications
{
    public class ActiveCustomerSpecification : Specification<Customer>
    {
        public override Expression<Func<Customer, bool>> ToExpression()
        {
            return customer => customer.IsActive;
        }
    }

    public class CustomerWithMinimumOrdersSpecification : Specification<Customer>
    {
        private readonly int _minimumOrders;

        public CustomerWithMinimumOrdersSpecification(int minimumOrders)
        {
            _minimumOrders = minimumOrders;
        }

        public override Expression<Func<Customer, bool>> ToExpression()
        {
            return customer => customer.GetOrderCount() >= _minimumOrders;
        }
    }

    public class CustomerByEmailSpecification : Specification<Customer>
    {
        private readonly string _email;

        public CustomerByEmailSpecification(string email)
        {
            _email = email;
        }

        public override Expression<Func<Customer, bool>> ToExpression()
        {
            return customer => customer.Email == _email;
        }
    }
}
