using static ViewModel.BaseDB;
using System.Data;
using System.Data.OleDb;
using Model;
namespace ViewModel
{
    public class ShippingAreasDB : BaseDB
    {
        public ShippingAreasList SelectAll()
        {
            command.CommandText =
                @"SELECT ShippingAreas.id, ShippingAreas.shippingPrice, ShippingAreas.shippingTime, 
                 ShippingAreas.idItems, Items.productName, 
                 ShippingAreas.idCountry, Countries.countryName
          FROM (ShippingAreas 
          INNER JOIN Items ON ShippingAreas.idItems = Items.id)
          INNER JOIN Countries ON ShippingAreas.idCountry = Countries.id";

            return new ShippingAreasList(base.Select());
        }

        // --- CreateModel ---
        protected override BaseEntity CreateModel(BaseEntity entity)
        {
            ShippingAreas p = entity as ShippingAreas;
            if (p != null)
            {
                p.Id = (int)reader["id"];
                p.ShippingPrice = reader["shippingPrice"]?.ToString();
                p.ShippingTime = reader["shippingTime"]?.ToString();

                // יצירת אובייקט פריט ומילוי השם מהשאילתה
                p.Item = new Items
                {
                    Id = (int)reader["idItems"],
                    ProductName = reader["productName"].ToString()
                };

                // יצירת אובייקט מדינה ומילוי השם מהשאילתה
                p.Country = new Countries
                {
                    Id = (int)reader["idCountry"],
                    CountryName = reader["countryName"].ToString()
                };
            }
            return p;
        }

        protected override BaseEntity NewEntity()
        {
            return new ShippingAreas();
        }

        // --- SelectById ---
        public static ShippingAreas SelectById(int id)
        {
            ShippingAreasDB db = new ShippingAreasDB();
            ShippingAreasList list = db.SelectAll();
            return list.Find(item => item.Id == id);
        }

        // --- Insert ---
        protected override void CreateInsertdSQL(BaseEntity entity, OleDbCommand cmd)
        {
            ShippingAreas p = entity as ShippingAreas;
            if (p != null && p.Item != null && p.Country != null)
            {
                // שימוש בסימני שאלה לפי סדר השדות ב-SQL
                string sqlStr = "INSERT INTO ShippingAreas (shippingPrice, shippingTime, idItems, idCountry) " +
                                "VALUES (?, ?, ?, ?)";

                cmd.CommandText = sqlStr;
                cmd.Parameters.Clear();

                // המרה למספרים (Price כ-double, השאר כ-int)
                cmd.Parameters.Add(new OleDbParameter("@ShippingPrice", double.Parse(p.ShippingPrice)));
                cmd.Parameters.Add(new OleDbParameter("@ShippingTime", int.Parse(p.ShippingTime)));
                cmd.Parameters.Add(new OleDbParameter("@idItems", (int)p.Item.Id));
                cmd.Parameters.Add(new OleDbParameter("@idCountry", (int)p.Country.Id));
            }
        }
      

        //// --- Update ---
        protected override void CreateUpdatedSQL(BaseEntity entity, OleDbCommand cmd)
        {
            ShippingAreas p = entity as ShippingAreas;
            if (p != null && p.Item != null && p.Country != null)
            {
                string sqlStr = "UPDATE ShippingAreas SET shippingPrice=?, shippingTime=?, " +
                                "idItems=?, idCountry=? WHERE id=?";

                cmd.CommandText = sqlStr;
                cmd.Parameters.Clear();

                // נתונים לעדכון (בפורמט מספרי)
                cmd.Parameters.Add(new OleDbParameter("@ShippingPrice", double.Parse(p.ShippingPrice)));
                cmd.Parameters.Add(new OleDbParameter("@ShippingTime", int.Parse(p.ShippingTime)));
                cmd.Parameters.Add(new OleDbParameter("@idItems", (int)p.Item.Id));
                cmd.Parameters.Add(new OleDbParameter("@idCountry", (int)p.Country.Id));

                // הפרמטר של ה-WHERE
                cmd.Parameters.Add(new OleDbParameter("@id", p.Id));
            }
        }
        

        // --- Delete ---
        protected override void CreateDeletedSQL(BaseEntity entity, OleDbCommand cmd)
        {
            ShippingAreas p = entity as ShippingAreas;
            if (p != null)
            {
                string sqlStr = "DELETE FROM ShippingAreas WHERE id=@id";
                cmd.CommandText = sqlStr;
                cmd.Parameters.Add(new OleDbParameter("@id", p.Id));
            }
        }
       
    }

}



