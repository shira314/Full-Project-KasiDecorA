using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model
{
    public class ItemPattern : BaseEntity
    {
        private string pattern;

        public string Pattern { get => pattern; set => pattern = value; }
        public override string ToString()
        {
            return base.ToString() + pattern;
        }
    }
}
