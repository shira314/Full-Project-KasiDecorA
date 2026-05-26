using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System;
using System.IO;

namespace Model
{
    public class Items : BaseEntity
    {
        private string productName;
        private Categories category;
        private string price;
        private string picture;
        private string description;
        private string quantityInStock;

        public string ProductName { get => productName; set => productName = value; }
        public Categories Category { get => category; set => category = value; }
        public string Price { get => price; set => price = value; }
        public string Picture { get => picture; set => picture = value; }
        public string Description { get => description; set => description = value; }
        public string QuantityInStock { get => quantityInStock; set => quantityInStock = value; }
        public override string ToString()
        {
            return base.ToString() + productName + " ," +category + " ," +Price + " ," +picture + " ," +description + " ," +quantityInStock;
        }
        public string PictureFullPath
        {
            get
            {
                if (string.IsNullOrWhiteSpace(Picture))
                    return null;

                string relativePath = Picture.TrimStart('/').Replace("/", "\\");

                return Path.Combine(AppDomain.CurrentDomain.BaseDirectory, relativePath);
            }
        }
    }
}
