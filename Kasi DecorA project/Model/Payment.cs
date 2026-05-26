using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model
{
    public class Payment : BaseEntity
    {
        private Customer customer;
        private string cardNumber;
        private DateTime expirationDate;
        private string backdigits;

        public Customer Customer { get => customer; set => customer = value; }
        public string CardNumber { get => cardNumber; set => cardNumber = value; }
        public DateTime ExpirationDate { get => expirationDate; set => expirationDate = value; }
        public string Backdigits { get => backdigits; set => backdigits = value; }
        public override string ToString()
        {
            return base.ToString() + customer + "," + cardNumber + "," + expirationDate + "," + backdigits;
        }
    }
}
