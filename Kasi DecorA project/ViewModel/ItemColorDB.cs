using static ViewModel.BaseDB;
using System.Data;
using System.Data.OleDb;
using Model;

namespace ViewModel
{
    public class ItemColorDB : BaseDB

    {
        public ItemColorList SelectAll()
        {
            command.CommandText = $"SELECT *  FROM ItemColor";

            ItemColorList ItemColorList = new ItemColorList(base.Select());
            return ItemColorList;
        }

        protected override BaseEntity CreateModel(BaseEntity entity)
        {
            ItemColor c = entity as ItemColor;
            c.ColorName = reader["colorName"].ToString();
            base.CreateModel(entity);
            return entity;
        }
        protected override BaseEntity NewEntity()
        {
            return new ItemColor();
        }

        static private ItemColorList listItC = new ItemColorList();
        public static ItemColor SelectById(int id)
        {
            ItemColorDB db = new ItemColorDB();
            listItC = db.SelectAll();

            ItemColor Color = listItC.Find(item => item.Id == id);
            return Color;
        }

        protected override void CreateDeletedSQL(BaseEntity entity, OleDbCommand cmd)
        {
            ItemColor c = entity as ItemColor;
            if (c != null)
            {
                string sqlStr = "DELETE FROM ItemColor WHERE id=@pid";

                cmd.CommandText = sqlStr;
                cmd.Parameters.Add(new OleDbParameter("@pid", c.Id));
            }
        }

        protected override void CreateInsertdSQL(BaseEntity entity, OleDbCommand cmd)
        {
            ItemColor c = entity as ItemColor;
            if (c != null)
            {
                string sqlStr = $"Insert INTO  ItemColor (ColorName) VALUES (@cName)";

                command.CommandText = sqlStr;
                command.Parameters.Add(new OleDbParameter("@cName", c.ColorName));
            }
        }

        protected override void CreateUpdatedSQL(BaseEntity entity, OleDbCommand cmd)
        {
            ItemColor c = entity as ItemColor;
            if (c != null)
            {
                string sqlStr = $"UPDATE ItemColor  SET ColorName=@cName WHERE ID=@id";

                command.CommandText = sqlStr;
                command.Parameters.Add(new OleDbParameter("@cName", c.ColorName));
                command.Parameters.Add(new OleDbParameter("@id", c.Id));
            }
        }
    }

    }
