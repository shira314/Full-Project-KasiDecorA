using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model
{
    public class Order : BaseEntity
    {
        private Customer customer;
        private DateTime orderDate;

        public Customer Customer { get => customer; set => customer = value; }
        public DateTime OrderDate { get => orderDate; set => orderDate = value; }
        public override string ToString()
        {
            return base.ToString() + customer+","+orderDate;
        }
    }
}
