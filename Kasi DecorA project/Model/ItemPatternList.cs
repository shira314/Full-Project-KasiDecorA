using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model
{
    public class ItemPatternList : List<ItemPattern>

    {
        public ItemPatternList() { }
        public ItemPatternList(IEnumerable<ItemPattern> list) : base(list) { }
        public ItemPatternList(IEnumerable<BaseEntity> list) : base(list.Cast<ItemPattern>().ToList()) { }

    }
}
