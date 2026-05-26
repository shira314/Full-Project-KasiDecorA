using static ViewModel.BaseDB;
using System.Data;
using System.Data.OleDb;
using Model;

namespace ViewModel
{
    public class CountriesDB : BaseDB

    {
        public CountriesList SelectAll()
        {
            command.CommandText = $"SELECT *  FROM Countries";

          CountriesList CountriesList = new CountriesList(base.Select());
            return CountriesList;
        }



        protected override BaseEntity CreateModel(BaseEntity entity)
        {
            Countries c = entity as Countries;
            c.CountryName = reader["countryName"].ToString();
            base.CreateModel(entity);
            return entity;
        }
        protected override BaseEntity NewEntity()
        {
            return new Countries();
        }
        static private CountriesList listCo = new CountriesList();
        public static Countries SelectById(int id)
        {
            CountriesDB db = new CountriesDB();
            listCo = db.SelectAll();

            Countries Co = listCo.Find(item => item.Id == id);
            return Co;
        }

        protected override void CreateDeletedSQL(BaseEntity entity, OleDbCommand cmd)
        {
            Countries c = entity as Countries;
            if (c != null)
            {
                string sqlStr = "DELETE FROM Countries WHERE id=@pid";

                cmd.CommandText = sqlStr;
                cmd.Parameters.Add(new OleDbParameter("@pid", c.Id));
            }
        }

        protected override void CreateInsertdSQL(BaseEntity entity, OleDbCommand cmd)
        {
            Countries c = entity as Countries;
            if (c != null)
            {
                string sqlStr = $"Insert INTO  Countries (CountryName) VALUES (@cName)";

                command.CommandText = sqlStr;
                command.Parameters.Add(new OleDbParameter("@cName", c.CountryName));
            }
        }

        protected override void CreateUpdatedSQL(BaseEntity entity, OleDbCommand cmd)
        {
            Countries c = entity as Countries;
            if (c != null)
            {
                string sqlStr = $"UPDATE Countries  SET CountryName=@cName WHERE ID=@id";

                command.CommandText = sqlStr;
                command.Parameters.Add(new OleDbParameter("@cName", c.CountryName));
                command.Parameters.Add(new OleDbParameter("@id", c.Id));
            }
        }
    }
}
