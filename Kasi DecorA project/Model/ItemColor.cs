using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model
{
    public class ItemColor : BaseEntity
    {
        private string colorName;

        public string ColorName { get => colorName; set => colorName = value; }
        public override string ToString()
        {
            return base.ToString() + colorName;
        }
    }
}
