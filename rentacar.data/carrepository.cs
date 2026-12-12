using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Data.SqlClient;

namespace rentacar.data
{
    public class carrepository : baserepository<car>
    {
        public carrepository() : base("cars")
        {
        }

        protected override string selectsql
        {
            get { return "select * from cars order by brand, model"; }
        }

        protected override void fill(car item, DataRow row)
        {
            item.brand = row["brand"].ToString();
            item.model = row["model"].ToString();
            item.caryear = (int)row["caryear"];
            item.plate = row["plate"].ToString();
            item.dailyprice = (decimal)row["dailyprice"];
            item.isavailable = (bool)row["isavailable"];
        }

        public override void add(car item)
        {
            db.run("insert into cars (brand, model, caryear, plate, dailyprice) values (@b, @m, @y, @p, @pr)",
                new SqlParameter("@b", item.brand),
                new SqlParameter("@m", item.model),
                new SqlParameter("@y", item.caryear),
                new SqlParameter("@p", item.plate),
                new SqlParameter("@pr", item.dailyprice));
        }

        public override void update(car item)
        {
            db.run("update cars set brand = @b, model = @m, caryear = @y, plate = @p, dailyprice = @pr where id = @id",
                new SqlParameter("@b", item.brand),
                new SqlParameter("@m", item.model),
                new SqlParameter("@y", item.caryear),
                new SqlParameter("@p", item.plate),
                new SqlParameter("@pr", item.dailyprice),
                new SqlParameter("@id", item.id));
        }
        public List<car> getavailable()
        {
            return getall().Where(c => c.isavailable).ToList();
        }
        public bool plateexists(string plate, int excludeid)
        {
            int count = (int)db.value("select count(*) from cars where plate = @p and id <> @id",
                new SqlParameter("@p", plate),
                new SqlParameter("@id", excludeid));
            return count > 0;
        }

        public bool hasrentals(int id)
        {
            int count = (int)db.value("select count(*) from rentals where carid = @id", new SqlParameter("@id", id));
            return count > 0;
        }
    }
}
