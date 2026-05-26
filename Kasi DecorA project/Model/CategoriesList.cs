using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model
{
    public class CategoriesList:List<Categories>

    {
        public CategoriesList() { }
        public CategoriesList(IEnumerable<Categories> list) : base(list) { }
        public CategoriesList(IEnumerable<BaseEntity> list) : base(list.Cast<Categories>().ToList()) { }

       
    }
}
