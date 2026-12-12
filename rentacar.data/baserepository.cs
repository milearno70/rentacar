using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Data.SqlClient;

namespace rentacar.data
{
    public abstract class baserepository<t> : irepository<t> where t : entity, new()
    {
        protected string tablename;

        public baserepository(string tablename)
        {
            this.tablename = tablename;
        }
        protected virtual string selectsql
        {
            get { return "select * from " + tablename; }
        }
        protected abstract void fill(t item, DataRow row);

        t create(DataRow row)
        {
            t item = new t();
            item.id = (int)row["id"];
            fill(item, row);
            return item;
        }

        public List<t> getall()
        {
            List<t> list = new List<t>();
            DataTable dt = db.gettable(selectsql);
            foreach (DataRow row in dt.Rows)
            {
                list.Add(create(row));
            }
            return list;
        }

        public t getbyid(int id)
        {
            return getall().FirstOrDefault(x => x.id == id);
        }

        public abstract void add(t item);

        public abstract void update(t item);

        public void delete(int id)
        {
            db.run("delete from " + tablename + " where id = @id", new SqlParameter("@id", id));
        }
    }
}
