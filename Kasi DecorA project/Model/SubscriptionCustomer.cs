using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model
{
    public class SubscriptionCustomer : Customer
    {
        private DateTime startDate;

        public DateTime StartDate { get => startDate; set => startDate = value; }
        public override string ToString()
        {
            return base.ToString() + startDate;
        }
    }
}
