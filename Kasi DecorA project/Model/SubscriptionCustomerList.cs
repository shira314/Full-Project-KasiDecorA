using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model
{
    public class SubscriptionCustomerList:List<SubscriptionCustomer>
    {
        public SubscriptionCustomerList() { }
        public SubscriptionCustomerList(IEnumerable<SubscriptionCustomer> list) : base(list) { }
        public SubscriptionCustomerList(IEnumerable<BaseEntity> list) : base(list.Cast<SubscriptionCustomer>().ToList()) { }

    }
}
