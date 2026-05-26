using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model
{
    public class Categories : BaseEntity
    {
        private string categoryName;

        public string CategoryName { get => categoryName; set => categoryName = value; }

        public override string ToString()
        {
            return base.ToString() + categoryName;
        }
    }
}
