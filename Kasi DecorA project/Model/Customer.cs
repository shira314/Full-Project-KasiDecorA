using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model
{
    public class Customer : BaseEntity
    {
        private string userName;
        private string customerPassword;
        private string mail;
        private string address;
        private string phoneNumber;
        private Countries country;
        private string profilePicture = "";

        public string UserName { get => userName; set => userName = value; }
        public string CustomerPassword { get => customerPassword; set => customerPassword = value; }
        public string Mail { get => mail; set => mail = value; }
        public string Address { get => address; set => address = value; }
        public string PhoneNumber { get => phoneNumber; set => phoneNumber = value; }
        public Countries Country { get => country; set => country = value; }
        public string ProfilePicture
        {
            get => profilePicture;
            set => profilePicture = value;
        }
        public override string ToString()
        {
            return base.ToString() + userName + " ," + customerPassword + " ," + mail + " ," + address + " ," +phoneNumber + " ," + country + " ," + profilePicture;
        }
    }
}
