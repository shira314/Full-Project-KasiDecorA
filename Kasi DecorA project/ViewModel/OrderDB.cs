using Model;
using System;
using System.Data;
using System.Data.OleDb;
using static ViewModel.BaseDB;


namespace ViewModel
{
    using System;
    using System.Data.OleDb;

    public class OrderDB : BaseDB
    {
        // --- SelectAll ---
        public OrderList SelectAll()
        {
            command.CommandText =
                @"SELECT [Order].id, [Order].orderDate, [Order].idCustomer,
                     Customer.userName, Customer.customerPassword, Customer.mail,
                     Customer.address, Customer.phoneNumber, Customer.idCountry
              FROM [Order]
              INNER JOIN Customer ON [Order].idCustomer = Customer.id";

            return new OrderList(base.Select());
        }

        // --- CreateModel ---
        protected override BaseEntity CreateModel(BaseEntity entity)
        {
            Order p = entity as Order;

            // ❗ חובה – הגדרת ה-ID
            p.Id = (int)reader["id"];
            p.OrderDate = DateTime.Parse(reader["orderDate"].ToString());
            p.Customer = CustomerDB.SelectById((int)reader["idCustomer"]);

            base.CreateModel(entity);
            return p;
        }

        protected override BaseEntity NewEntity()
        {
            return new Order();
        }

        // --- SelectById ---
        public static Order SelectById(int id)
        {
            OrderDB db = new OrderDB();
            OrderList list = db.SelectAll();
            return list.Find(item => item.Id == id);
        }

        // --- Insert ---
        protected override void CreateInsertdSQL(BaseEntity entity, OleDbCommand cmd)
        {
            Order p = entity as Order;

            if (p != null)
            {
                if (p.Customer == null || p.Customer.Id <= 0)
                {
                    throw new Exception("Customer is missing or Customer.Id is 0");
                }

                cmd.CommandText = "INSERT INTO [Order] ([orderDate], [idCustomer]) VALUES (?, ?)";

                cmd.Parameters.Clear();

                cmd.Parameters.Add("@orderDate", OleDbType.Date).Value = p.OrderDate;
                cmd.Parameters.Add("@idCustomer", OleDbType.Integer).Value = p.Customer.Id;
            }
        }
        // --- Update ---
        protected override void CreateUpdatedSQL(BaseEntity entity, OleDbCommand cmd)
        {
            Order c = entity as Order;
            if (c != null)
            {
                string sqlStr = "UPDATE [Order] SET orderDate=@orderDate, idCustomer=@idCustomer WHERE id=@id";
                cmd.CommandText = sqlStr;
                cmd.Parameters.Add(new OleDbParameter("@orderDate", c.OrderDate));
                cmd.Parameters.Add(new OleDbParameter("@idCustomer", c.Customer.Id));
                cmd.Parameters.Add(new OleDbParameter("@id", c.Id));
            }
        }

        // --- Delete ---
        protected override void CreateDeletedSQL(BaseEntity entity, OleDbCommand cmd)
        {
            Order c = entity as Order;
            if (c != null)
            {
                string sqlStr = "DELETE FROM [Order] WHERE id=@pid";
                cmd.CommandText = sqlStr;
                cmd.Parameters.Add(new OleDbParameter("@pid", c.Id));
            }
        }
    }

}
