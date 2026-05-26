using static ViewModel.BaseDB;
using System.Data;
using System.Data.OleDb;
using Model;
using System;
using System.Collections.Generic;
using System.Linq;

namespace ViewModel
{
    public class ItemCartDB : BaseDB
    {

        public ItemCartList SelectOpenCartByCustomer(int customerId)
        {
            command.Parameters.Clear();

            command.CommandText =
                @"SELECT * 
          FROM ItemCart
          WHERE idCustomer = ?
          AND (idOrder IS NULL OR idOrder = 0)";

            command.Parameters.Add(new OleDbParameter("@idCustomer", customerId));

            return new ItemCartList(base.Select());
        }
        // --- SelectAll ---
        public ItemCartList SelectAll()
        {
            command.CommandText =
                @"SELECT ItemCart.id, ItemCart.amount, ItemCart.lettering, ItemCart.idOrder, ItemCart.idItems, ItemCart.idCustomer, 
                         ItemCart.idItemColor, ItemCart.idItemPattern
                  FROM ItemCart";

            return new ItemCartList(base.Select());
        }

       
        protected override BaseEntity CreateModel(BaseEntity entity)
        {
            ItemCart p = entity as ItemCart;

            if (p != null)
            {
                p.Id = (int)reader["id"];

                p.Amount = reader["amount"].ToString();

                p.Lettering =
                    reader["lettering"] != DBNull.Value
                    ? reader["lettering"].ToString()
                    : "";

                // ORDER
                if (reader["idOrder"] != DBNull.Value)
                {
                    int orderId = Convert.ToInt32(reader["idOrder"]);

                    if (orderId > 0)
                    {
                        p.Order = OrderDB.SelectById(orderId);
                    }
                }

                // ITEM
                if (reader["idItems"] != DBNull.Value)
                {
                    p.Item = ItemsDB.SelectById(
                        Convert.ToInt32(reader["idItems"]));
                }

                // CUSTOMER
                if (reader["idCustomer"] != DBNull.Value)
                {
                    p.Customer = CustomerDB.SelectById(
                        Convert.ToInt32(reader["idCustomer"]));
                }

                // COLOR
                if (reader["idItemColor"] != DBNull.Value)
                {
                    p.Color = ItemColorDB.SelectById(
                        Convert.ToInt32(reader["idItemColor"]));
                }

                // PATTERN
                if (reader["idItemPattern"] != DBNull.Value)
                {
                    p.Pattern = ItemPatternDB.SelectById(
                        Convert.ToInt32(reader["idItemPattern"]));
                }
            }

            return p;
        }
        protected override BaseEntity NewEntity()
        {
            return new ItemCart();
        }

        // --- SelectById ---
        public static ItemCart SelectById(int id)
        {
            ItemCartDB db = new ItemCartDB();
            ItemCartList list = db.SelectAll();
            return list.Find(item => item.Id == id);
        }

        // --- Insert ---
        protected override void CreateInsertdSQL(BaseEntity entity, OleDbCommand cmd)
        {
            ItemCart p = entity as ItemCart;
            if (p != null)
            {
                // שימוש בסימני שאלה עבור Access - הסדר קריטי!
                string sqlStr = "INSERT INTO ItemCart (amount, lettering, idOrder, idItems, idCustomer, idItemColor, idItemPattern) " +
                                "VALUES (?, ?, ?, ?, ?, ?, ?)";

                cmd.CommandText = sqlStr;
                cmd.Parameters.Clear();

                cmd.Parameters.Add(new OleDbParameter("@amount", p.Amount ?? "1"));
                cmd.Parameters.Add(new OleDbParameter("@lettering", p.Lettering ?? ""));

                // אם אין הזמנה (הוספה לסל), נשלח DBNull
                if (p.Order == null || p.Order.Id == 0)
                    cmd.Parameters.Add(new OleDbParameter("@idOrder", DBNull.Value));
                else
                    cmd.Parameters.Add(new OleDbParameter("@idOrder", (int)p.Order.Id));

                cmd.Parameters.Add(new OleDbParameter("@idItems", p.Item != null ? (int)p.Item.Id : 0));
                cmd.Parameters.Add(new OleDbParameter("@idCustomer", p.Customer != null ? (int)p.Customer.Id : 0));
                cmd.Parameters.Add(new OleDbParameter("@idItemColor", p.Color != null ? (int)p.Color.Id : 0));
                cmd.Parameters.Add(new OleDbParameter("@idItemPattern", p.Pattern != null ? (int)p.Pattern.Id : 0));
            }
        }

        // --- Update ---
        protected override void CreateUpdatedSQL(BaseEntity entity, OleDbCommand cmd)
        {
            ItemCart c = entity as ItemCart;
            if (c != null)
            {
                // עדכון שורה קיימת - ה-ID של השורה חייב להיות הפרמטר האחרון
                string sqlStr = "UPDATE ItemCart SET amount=?, lettering=?, idOrder=?, idItems=?, " +
                                "idCustomer=?, idItemColor=?, idItemPattern=? WHERE id=?";

                cmd.CommandText = sqlStr;
                cmd.Parameters.Clear();

                cmd.Parameters.Add(new OleDbParameter("@amount", c.Amount));
                cmd.Parameters.Add(new OleDbParameter("@lettering", c.Lettering ?? ""));

                if (c.Order == null || c.Order.Id == 0)
                    cmd.Parameters.Add(new OleDbParameter("@idOrder", DBNull.Value));
                else
                    cmd.Parameters.Add(new OleDbParameter("@idOrder", (int)c.Order.Id));

                cmd.Parameters.Add(new OleDbParameter("@idItems", (int)c.Item.Id));
                cmd.Parameters.Add(new OleDbParameter("@idCustomer", (int)c.Customer.Id));
                cmd.Parameters.Add(new OleDbParameter("@idItemColor", (int)c.Color.Id));
                cmd.Parameters.Add(new OleDbParameter("@idItemPattern", (int)c.Pattern.Id));

                // פרמטר ה-WHERE (ה-ID של השורה)
                cmd.Parameters.Add(new OleDbParameter("@id", c.Id));
            }
        }

        // --- Delete ---
        protected override void CreateDeletedSQL(BaseEntity entity, OleDbCommand cmd)
        {
            ItemCart c = entity as ItemCart;
            if (c != null)
            {
                string sqlStr = "DELETE FROM ItemCart WHERE id=?";
                cmd.CommandText = sqlStr;
                cmd.Parameters.Clear();
                cmd.Parameters.Add(new OleDbParameter("@id", c.Id));
            }
        }

        public ItemCartList SelectByOrderId(int orderId)
        {
            command.Parameters.Clear();

            command.CommandText =
                @"SELECT ItemCart.id, ItemCart.amount, ItemCart.lettering,
                 ItemCart.idOrder, ItemCart.idItems, ItemCart.idCustomer,
                 ItemCart.idItemColor, ItemCart.idItemPattern
          FROM ItemCart
          WHERE ItemCart.idOrder = ?";

            command.Parameters.Add(new OleDbParameter("@idOrder", orderId));

            return new ItemCartList(base.Select());
        }

        public int ConnectItemToOrder(int cartItemId, int orderId)
        {
            command.Parameters.Clear();

            command.CommandText =
                "UPDATE ItemCart SET idOrder = ? WHERE id = ?";

            command.Parameters.Add(new OleDbParameter("@idOrder", orderId));
            command.Parameters.Add(new OleDbParameter("@id", cartItemId));

            if (connection.State != ConnectionState.Open)
                connection.Open();

            return command.ExecuteNonQuery();
        }
    }
}