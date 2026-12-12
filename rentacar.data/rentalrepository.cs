using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Data.SqlClient;

namespace rentacar.data
{
    public class rentalrepository : baserepository<rental>
    {
        public rentalrepository() : base("rentals")
        {
        }
        protected override string selectsql
        {
            get
            {
                return @"select r.id, r.carid, r.customerid,
                                c.brand + ' ' + c.model + ' (' + c.plate + ')' as carname,
                                cu.fullname as customername,
                                r.startdate, r.enddate, r.totalprice, r.isreturned
                         from rentals r
                         join cars c on c.id = r.carid
                         join customers cu on cu.id = r.customerid
                         order by r.id desc";
            }
        }

        protected override void fill(rental item, DataRow row)
        {
            item.carid = (int)row["carid"];
            item.customerid = (int)row["customerid"];
            item.carname = row["carname"].ToString();
            item.customername = row["customername"].ToString();
            item.startdate = (DateTime)row["startdate"];
            item.enddate = (DateTime)row["enddate"];
            item.totalprice = (decimal)row["totalprice"];
            item.isreturned = (bool)row["isreturned"];
        }
        public override void add(rental item)
        {
            string sql = "set xact_abort on; begin transaction; " +
                         "insert into rentals (carid, customerid, startdate, enddate, totalprice) values (@car, @cus, @s, @e, @t); " +
                         "update cars set isavailable = 0 where id = @car; " +
                         "commit;";
            db.run(sql,
                new SqlParameter("@car", item.carid),
                new SqlParameter("@cus", item.customerid),
                new SqlParameter("@s", item.startdate),
                new SqlParameter("@e", item.enddate),
                new SqlParameter("@t", item.totalprice));
        }

        public override void update(rental item)
        {
            db.run("update rentals set startdate = @s, enddate = @e, totalprice = @t where id = @id",
                new SqlParameter("@s", item.startdate),
                new SqlParameter("@e", item.enddate),
                new SqlParameter("@t", item.totalprice),
                new SqlParameter("@id", item.id));
        }
        public void returncar(rental item)
        {
            db.run("update rentals set isreturned = 1 where id = @id; update cars set isavailable = 1 where id = @car",
                new SqlParameter("@id", item.id),
                new SqlParameter("@car", item.carid));
            item.isreturned = true;
        }

        public List<rental> getactive()
        {
            return getall().Where(r => !r.isreturned).ToList();
        }
    }
}
