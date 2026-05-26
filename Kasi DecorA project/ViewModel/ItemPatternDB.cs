using static ViewModel.BaseDB;
using System.Data;
using System.Data.OleDb;
using Model;

namespace ViewModel
{
    public class ItemPatternDB : BaseDB

    {
        public ItemPatternList SelectAll()
        {
            command.CommandText = $"SELECT *  FROM ItemPattern";

            ItemPatternList ItemPatternList = new ItemPatternList(base.Select());
            return ItemPatternList;
        }

        protected override BaseEntity CreateModel(BaseEntity entity)
        {
            ItemPattern c = entity as ItemPattern;
            c.Pattern = reader["pattern"].ToString();
            base.CreateModel(entity);
            return entity;
        }
        protected override BaseEntity NewEntity()
        {
            return new ItemPattern();
        }

        static private ItemPatternList listItP = new ItemPatternList();
        public static ItemPattern SelectById(int id)
        {
            ItemPatternDB db = new ItemPatternDB();
            listItP = db.SelectAll();

            ItemPattern Pattern = listItP.Find(item => item.Id == id);
            return Pattern;
        }

        protected override void CreateDeletedSQL(BaseEntity entity, OleDbCommand cmd)
        {
            ItemPattern c = entity as ItemPattern;
            if (c != null)
            {
                string sqlStr = "DELETE FROM ItemPattern WHERE id=@pid";

                cmd.CommandText = sqlStr;
                cmd.Parameters.Add(new OleDbParameter("@pid", c.Id));
            }
        }

        protected override void CreateInsertdSQL(BaseEntity entity, OleDbCommand cmd)
        {
            ItemPattern c = entity as ItemPattern;
            if (c != null)
            {
                string sqlStr = $"Insert INTO  ItemPattern (pattern) VALUES (@pName)";

                command.CommandText = sqlStr;
                command.Parameters.Add(new OleDbParameter("@pName", c.Pattern));
            }
        }

        protected override void CreateUpdatedSQL(BaseEntity entity, OleDbCommand cmd)
        {
            ItemPattern c = entity as ItemPattern;
            if (c != null)
            {
                string sqlStr = $"UPDATE ItemPattern  SET pattern=@cName WHERE ID=@id";

                command.CommandText = sqlStr;
                command.Parameters.Add(new OleDbParameter("@cName", c.Pattern));
                command.Parameters.Add(new OleDbParameter("@id", c.Id));
            }
        }
    }
}
