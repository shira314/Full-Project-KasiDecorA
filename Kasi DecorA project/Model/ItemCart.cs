using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model
{
    public class ItemCart : BaseEntity
    {
        private Order order;
        private Items item;
        private Customer customer;
        private string amount;
        private ItemColor color;
        private ItemPattern pattern;
        private string lettering;

        public Order? Order { get => order; set => order = value; }
        public Items Item { get => item; set => item = value; }
        public Customer Customer { get => customer; set => customer = value; }
        public string Amount { get => amount; set => amount = value; }
        public ItemColor Color { get => color; set => color = value; }
        public ItemPattern Pattern { get => pattern; set => pattern = value; }
        public string Lettering { get => lettering; set => lettering = value; }

        public override string ToString()
        {
            return base.ToString() + order + " ," +item + " ," +customer + " ," +amount + " ," +color + " ," +pattern + " ," +lettering;
        }
    }
}
