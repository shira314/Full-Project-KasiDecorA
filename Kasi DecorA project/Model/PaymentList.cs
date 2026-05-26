using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model
{
    public class PaymentList:List<Payment>
    {
        public PaymentList() { }
        public PaymentList(IEnumerable<Payment> list) : base(list) { }
        public PaymentList(IEnumerable<BaseEntity> list) : base(list.Cast<Payment>().ToList()) { }

    }
}
