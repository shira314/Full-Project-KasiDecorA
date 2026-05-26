using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model
{
    public class ItemCartList:List<ItemCart>
    {
        public ItemCartList() { }
        public ItemCartList(IEnumerable<ItemCart> list) : base(list) { }
        public ItemCartList(IEnumerable<BaseEntity> list) : base(list.Cast<ItemCart>().ToList()) { }

    }
}
