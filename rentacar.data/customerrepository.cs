using System.Data;
using System.Data.SqlClient;

namespace rentacar.data
{
    public class customerrepository : baserepository<customer>
    {
        public customerrepository() : base("customers")
        {
        }

        protected override string selectsql
        {
            get { return "select * from customers order by fullname"; }
        }

        protected override void fill(customer item, DataRow row)
        {
            item.fullname = row["fullname"].ToString();
            item.phone = row["phone"].ToString();
            item.licenseno = row["licenseno"].ToString();
        }

        public override void add(customer item)
        {
            db.run("insert into customers (fullname, phone, licenseno) values (@n, @p, @l)",
                new SqlParameter("@n", item.fullname),
                new SqlParameter("@p", item.phone),
                new SqlParameter("@l", item.licenseno));
        }

        public override void update(customer item)
        {
            db.run("update customers set fullname = @n, phone = @p, licenseno = @l where id = @id",
                new SqlParameter("@n", item.fullname),
                new SqlParameter("@p", item.phone),
                new SqlParameter("@l", item.licenseno),
                new SqlParameter("@id", item.id));
        }
        public bool hasrentals(int id)
        {
            int count = (int)db.value("select count(*) from rentals where customerid = @id", new SqlParameter("@id", id));
            return count > 0;
        }
    }
}
