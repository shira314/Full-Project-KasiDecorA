using Model;
using System.Data.OleDb;
using static ViewModel.BaseDB;

namespace ViewModel
{
    public class AdminDB : BaseDB
    {
        public AdminList SelectAll()
        {
            command.CommandText = $"SELECT * FROM Admin";

            AdminList adminList = new AdminList(base.Select());

            return adminList;
        }

        protected override BaseEntity CreateModel(BaseEntity entity)
        {
            Admin a = entity as Admin;

            a.AdminUserName = reader["adminUserName"].ToString();
            a.AdminPassword = reader["adminPassword"].ToString();
            a.Mail = reader["mail"].ToString();

            base.CreateModel(entity);

            return a;
        }

        protected override BaseEntity NewEntity()
        {
            return new Admin();
        }

        public static Admin SelectById(int id)
        {
            AdminDB db = new AdminDB();

            AdminList list = db.SelectAll();

            Admin a = list.Find(item => item.Id == id);

            return a;
        }

        public int SelectLastInsertedId()
        {
            command.CommandText = "SELECT MAX(id) FROM Admin";

            if (connection.State != System.Data.ConnectionState.Open)
                connection.Open();

            return (int)command.ExecuteScalar();
        }

        protected override void CreateDeletedSQL(BaseEntity entity, OleDbCommand cmd)
        {
            Admin a = entity as Admin;

            if (a != null)
            {
                string sqlStr = "DELETE FROM Admin WHERE id=@pid";

                cmd.CommandText = sqlStr;

                cmd.Parameters.Add(new OleDbParameter("@pid", a.Id));
            }
        }

        protected override void CreateInsertdSQL(BaseEntity entity, OleDbCommand cmd)
        {
            Admin a = entity as Admin;

            if (a != null)
            {
                string sqlStr =
                    "INSERT INTO Admin (adminUserName, adminPassword, mail) " +
                    "VALUES (?, ?, ?)";

                cmd.CommandText = sqlStr;

                cmd.Parameters.Clear();

                cmd.Parameters.Add(new OleDbParameter("@uName", a.AdminUserName));
                cmd.Parameters.Add(new OleDbParameter("@pName", a.AdminPassword));
                cmd.Parameters.Add(new OleDbParameter("@mName", a.Mail));
            }
        }

        protected override void CreateUpdatedSQL(BaseEntity entity, OleDbCommand cmd)
        {
            Admin a = entity as Admin;

            if (a != null)
            {
                string sqlStr =
                    "UPDATE Admin SET adminUserName=?, adminPassword=?, mail=? " +
                    "WHERE id=?";

                cmd.CommandText = sqlStr;

                cmd.Parameters.Clear();

                cmd.Parameters.Add(new OleDbParameter("@uName", a.AdminUserName));
                cmd.Parameters.Add(new OleDbParameter("@pName", a.AdminPassword));
                cmd.Parameters.Add(new OleDbParameter("@mName", a.Mail));

                cmd.Parameters.Add(new OleDbParameter("@id", a.Id));
            }
        }
    }
}