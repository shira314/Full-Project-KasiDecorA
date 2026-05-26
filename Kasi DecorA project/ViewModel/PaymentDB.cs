using Model;
using System;
using System.Data;
using System.Data.OleDb;
using static ViewModel.BaseDB;


namespace ViewModel
{
    using System;
    using System.Data.OleDb;

    public class PaymentDB : BaseDB
    {
        // --- SelectAll ---
        public PaymentList SelectAll()
        {
            command.CommandText =
                @"SELECT Payment.id, Payment.cardNumber, Payment.expirationDate, Payment.backdigits, Payment.idCustomer
              FROM Payment";

            return new PaymentList(base.Select());
        }

        // --- CreateModel ---
        protected override BaseEntity CreateModel(BaseEntity entity)
        {
            Payment p = entity as Payment;

            // ❗ חובה – הגדרת ה-ID
            p.Id = (int)reader["id"];
            p.CardNumber = reader["cardNumber"].ToString();
            p.Backdigits = reader["backdigits"].ToString();
            p.ExpirationDate = DateTime.Parse(reader["expirationDate"].ToString());
            p.Customer = CustomerDB.SelectById((int)reader["idCustomer"]);

            base.CreateModel(entity);
            return p;
        }

        protected override BaseEntity NewEntity()
        {
            return new Payment();
        }

        // --- SelectById ---
        public static Payment SelectById(int id)
        {
            PaymentDB db = new PaymentDB();
            PaymentList list = db.SelectAll();
            return list.Find(item => item.Id == id);
        }

        // --- Insert ---
        protected override void CreateInsertdSQL(BaseEntity entity, OleDbCommand cmd)
        {
            Payment p = entity as Payment;
            if (p != null && p.Customer != null)
            {
                // שימוש בסימני שאלה מבטיח ש-Access לא יתבלבל בין השדות
                string sqlStr = "INSERT INTO Payment (cardNumber, expirationDate, BackDigits, idCustomer) " +
                                "VALUES (?, ?, ?, ?)";

                cmd.CommandText = sqlStr;
                cmd.Parameters.Clear(); // חשוב: מנקה פרמטרים קודמים

                // הוספה לפי הסדר המדויק של סימני השאלה:

                // 1. cardNumber (טקסט קצר ב-Access)
                cmd.Parameters.Add(new OleDbParameter("@cardNumber", p.CardNumber));

                // 2. expirationDate (תאריך ב-Access) - המרה מפורשת ל-Date
                OleDbParameter dateParam = new OleDbParameter("@expirationDate", OleDbType.Date);
                dateParam.Value = p.ExpirationDate;
                cmd.Parameters.Add(dateParam);

                // 3. backdigits (טקסט קצר ב-Access)
                cmd.Parameters.Add(new OleDbParameter("@backdigits", p.Backdigits));

                // 4. idCustomer (מספר ב-Access) - חובה להעביר כ-int
                cmd.Parameters.Add(new OleDbParameter("@idCustomer", (int)p.Customer.Id));
            }
        }

        // --- Update ---
        protected override void CreateUpdatedSQL(BaseEntity entity, OleDbCommand cmd)
        {
            Payment p = entity as Payment;
            if (p != null && p.Customer != null)
            {
                string sqlStr = "UPDATE Payment SET cardNumber=?, expirationDate=?, BackDigits=?, idCustomer=? " +
                                "WHERE id=?";

                cmd.CommandText = sqlStr;
                cmd.Parameters.Clear();

                cmd.Parameters.Add(new OleDbParameter("@cardNumber", p.CardNumber));

                OleDbParameter dateParam = new OleDbParameter("@expirationDate", OleDbType.Date);
                dateParam.Value = p.ExpirationDate;
                cmd.Parameters.Add(dateParam);

                cmd.Parameters.Add(new OleDbParameter("@backdigits", p.Backdigits));
                cmd.Parameters.Add(new OleDbParameter("@idCustomer", (int)p.Customer.Id));

                // ה-ID של ה-Update תמיד אחרון בסדר הפרמטרים
                cmd.Parameters.Add(new OleDbParameter("@id", p.Id));
            }
        }

        // --- Delete ---
        protected override void CreateDeletedSQL(BaseEntity entity, OleDbCommand cmd)
        {
            Payment p = entity as Payment;
            if (p != null)
            {
                string sqlStr = "DELETE FROM Payment WHERE id=@id";
                cmd.CommandText = sqlStr;
                cmd.Parameters.Add(new OleDbParameter("@id", p.Id));
            }
        }
    }

}
