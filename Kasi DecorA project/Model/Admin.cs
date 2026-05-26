using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model
{
    public class Admin : BaseEntity
    {
        private string adminUserName;
        private string adminPassword;
        private string mail;

        public string AdminUserName { get => adminUserName; set => adminUserName = value; }
        public string AdminPassword { get => adminPassword; set => adminPassword = value; }
        public string Mail { get => mail; set => mail = value; }

        public override string ToString()
        {
            return base.ToString() + adminUserName + "," + adminPassword + "," + mail;
        }
    }
}
