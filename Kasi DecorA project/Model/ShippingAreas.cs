using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model
{
      public class ShippingAreas : BaseEntity
    {
        private Items item;
        private Countries country;
        private string shippingPrice;
        private string shippingTime;

        public Items Item { get => item; set => item = value; }
        public Countries Country { get => country; set => country = value; }
        public string ShippingPrice { get => shippingPrice; set => shippingPrice = value; }
        public string ShippingTime { get => shippingTime; set => shippingTime = value; }
        public override string ToString()
        {
            return $"ID: {Id}, Price: {ShippingPrice}, Time: {ShippingTime}, Item: {Item.ProductName}, Country: {Country.CountryName}";
        }
    }
}
