using Model;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.OleDb;
using static ViewModel.BaseDB;

namespace ViewModel
{
    public class CategoriesDB : BaseDB

    {
        public CategoriesList SelectAll()
        {
            command.CommandText = $"SELECT *  FROM Categories";

            CategoriesList CategoriesList = new CategoriesList(base.Select());
            return CategoriesList;
        }

        protected override BaseEntity CreateModel(BaseEntity entity)
        {
            Categories c = entity as Categories;
            c.CategoryName = reader["categoryName"].ToString();
            base.CreateModel(entity);
            return entity;
        }
        protected override BaseEntity NewEntity()
        {
            return new Categories();
        }
        static private CategoriesList listC = new CategoriesList();
        public static Categories SelectById(int id)
        {
            CategoriesDB db = new CategoriesDB();
            listC = db.SelectAll();

            Categories C = listC.Find(item => item.Id == id);
            return C;
        }

        protected override void CreateDeletedSQL(BaseEntity entity, OleDbCommand cmd)
        {
            Categories c = entity as Categories;
            if (c != null)
            {
                string sqlStr = "DELETE FROM Categories WHERE id=@pid";

                cmd.CommandText = sqlStr;
                cmd.Parameters.Add(new OleDbParameter("@pid", c.Id));
            }
        }

        protected override void CreateInsertdSQL(BaseEntity entity, OleDbCommand cmd)
        {
            Categories c = entity as Categories;
            if (c != null)
            {
                string sqlStr = $"Insert INTO  Categories (CategoryName) VALUES (@cName)";

                command.CommandText = sqlStr;
                command.Parameters.Add(new OleDbParameter("@cName", c.CategoryName));
            }
        }

        protected override void CreateUpdatedSQL(BaseEntity entity, OleDbCommand cmd)
        {
            Categories c = entity as Categories;
            if (c != null)
            {
                string sqlStr = $"UPDATE Categories  SET CategoryName=@cName WHERE ID=@id";

                command.CommandText = sqlStr;
                command.Parameters.Add(new OleDbParameter("@cName", c.CategoryName));
                command.Parameters.Add(new OleDbParameter("@id", c.Id));
            }
        }
        //protected override void CreateDeletedSQL(BaseEntity entity, OleDbCommand cmd)
        //{
        //    Categories c = entity as Categories;
        //    if (c != null)
        //    {
        //        string sqlStr = $"DELETE FROM Categories where id=@pid";

        //        command.CommandText = sqlStr;
        //        command.Parameters.Add(new OleDbParameter("@pid", c.Id));
        //    }
        //}
        //protected override void CreateInsertdSQL(BaseEntity entity, OleDbCommand cmd)
        //{
        //    Categories c = entity as Categories;
        //    if (c != null)
        //    {
        //        string sqlStr = $"Insert INTO  Categories (CategoryName) VALUES (@cName)";

        //        command.CommandText = sqlStr;
        //        command.Parameters.Add(new OleDbParameter("@cName", c.CategoryName));
        //    }
        //}

        
    }
}
