using System;
using System.Collections.Generic;
using System.Data;
using System.Data.OleDb;
using Model;

namespace ViewModel
{
    public class SubscriptionCustomerDB : CustomerDB
    {
        public SubscriptionCustomerList SelectAll()
        {
            command.CommandText =
                @"SELECT SubscriptionCustomer.id, SubscriptionCustomer.StartDate, 
                       Customer.userName, Customer.customerPassword, Customer.mail, 
                       Customer.address, Customer.phoneNumber, Customer.idCountry
                FROM SubscriptionCustomer 
                INNER JOIN Customer ON SubscriptionCustomer.id = Customer.id";

            SubscriptionCustomerList list = new SubscriptionCustomerList(base.Select());
            return list;
        }

        protected override BaseEntity CreateModel(BaseEntity entity)
        {
            SubscriptionCustomer c = entity as SubscriptionCustomer;

            c.Id = (int)reader["id"];
            c.StartDate = DateTime.Parse(reader["StartDate"].ToString());
            c.UserName = reader["userName"].ToString();
            c.CustomerPassword = reader["customerPassword"].ToString();
            c.Mail = reader["mail"].ToString();
            c.Address = reader["address"].ToString();
            c.PhoneNumber = reader["phoneNumber"].ToString();
            c.Country = CountriesDB.SelectById((int)reader["idCountry"]);

            return c;
        }

        protected override BaseEntity NewEntity()
        {
            return new SubscriptionCustomer();
        }

        public static SubscriptionCustomer SelectById(int id)
        {
            SubscriptionCustomerDB db = new SubscriptionCustomerDB();
            SubscriptionCustomerList list = db.SelectAll();
            return list.Find(item => item.Id == id);
        }

        
        protected override void CreateInsertdSQL(BaseEntity entity, OleDbCommand cmd)
        {
            SubscriptionCustomer p = entity as SubscriptionCustomer;
            if (p != null)
            {
                
                cmd.CommandText = "INSERT INTO SubscriptionCustomer ([StartDate], [id]) VALUES (@orderDate, @idCustomer)";

                
                cmd.Parameters.Add("@orderDate", OleDbType.Date).Value = p.StartDate;
                cmd.Parameters.Add("@idCustomer", OleDbType.Integer).Value = p.Id;
            }
        }

       
        public void InsertForExistingCustomer(SubscriptionCustomer sub, int existingCustomerId)
        {
            sub.Id = existingCustomerId;

            try
            {
                if (connection.State != ConnectionState.Open) connection.Open();

                using (OleDbCommand cmd = new OleDbCommand())
                {
                    cmd.Connection = connection;
                    cmd.Parameters.Clear();
                    this.CreateInsertdSQL(sub, cmd);
                    cmd.ExecuteNonQuery();
                }
            }
            catch (Exception ex)
            {
                throw new Exception("שגיאה ברישום המנוי: " + ex.Message);
            }
        }

        // דריסת Insert הרגיל למניעת כפילות מול BaseDB
        public override void Insert(BaseEntity entity)
        {
            SubscriptionCustomer sub = entity as SubscriptionCustomer;
            if (sub == null) return;

            // רק אם זה לקוח חדש לגמרי ב-2 הטבלאות, נשתמש בלוגיקה של אבא
            base.Insert(entity);
        }

        protected override void CreateUpdatedSQL(BaseEntity entity, OleDbCommand cmd)
        {
            SubscriptionCustomer c = entity as SubscriptionCustomer;
            if (c != null)
            {
                cmd.CommandText = "UPDATE SubscriptionCustomer SET [StartDate]=@startDate WHERE [id]=@id";
                cmd.Parameters.Add("@startDate", OleDbType.Date).Value = c.StartDate;
                cmd.Parameters.Add("@id", OleDbType.Integer).Value = c.Id;
            }
        }

        protected override void CreateDeletedSQL(BaseEntity entity, OleDbCommand cmd)
        {
            SubscriptionCustomer c = entity as SubscriptionCustomer;
            if (c != null)
            {
                cmd.CommandText = "DELETE FROM SubscriptionCustomer WHERE [id]=@pid";
                cmd.Parameters.Add("@pid", OleDbType.Integer).Value = c.Id;
            }
        }
    }
}