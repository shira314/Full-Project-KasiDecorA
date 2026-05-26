using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model
{
    public class ItemColorList:List<ItemColor>
    {
        public ItemColorList() { }
        public ItemColorList(IEnumerable<ItemColor> list) : base(list) { }
        public ItemColorList(IEnumerable<BaseEntity> list) : base(list.Cast<ItemColor>().ToList()) { }

    }
}
