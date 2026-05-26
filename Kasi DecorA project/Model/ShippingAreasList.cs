using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model
{
    public class ShippingAreasList:List<ShippingAreas>
    {
        public ShippingAreasList() { }
        public ShippingAreasList(IEnumerable<ShippingAreas> list) : base(list) { }
        public ShippingAreasList(IEnumerable<BaseEntity> list) : base(list.Cast<ShippingAreas>().ToList()) { }

    }
}
