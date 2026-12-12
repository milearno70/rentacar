using System.Configuration;
using System.Data;
using System.Data.SqlClient;

namespace rentacar.data
{
    public class db
    {
        static string getconnstring(string dbname)
        {
            string baseConn = ConfigurationManager.ConnectionStrings["RentCarDb"].ConnectionString;
            SqlConnectionStringBuilder builder = new SqlConnectionStringBuilder(baseConn);
            builder.InitialCatalog = dbname;
            return builder.ConnectionString;
        }

        public static DataTable gettable(string sql, params SqlParameter[] ps)
        {
            DataTable dt = new DataTable();
            using (SqlConnection con = new SqlConnection(getconnstring("rentcardb")))
            {
                SqlDataAdapter da = new SqlDataAdapter(sql, con);
                da.SelectCommand.Parameters.AddRange(ps);
                da.Fill(dt);
            }
            return dt;
        }

        public static void run(string sql, params SqlParameter[] ps)
        {
            using (SqlConnection con = new SqlConnection(getconnstring("rentcardb")))
            {
                SqlCommand cmd = new SqlCommand(sql, con);
                cmd.Parameters.AddRange(ps);
                con.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public static object value(string sql, params SqlParameter[] ps)
        {
            using (SqlConnection con = new SqlConnection(getconnstring("rentcardb")))
            {
                SqlCommand cmd = new SqlCommand(sql, con);
                cmd.Parameters.AddRange(ps);
                con.Open();
                return cmd.ExecuteScalar();
            }
        }

        // proqram ilk dəfə açılanda baza və cədvəllər yaranır
        public static void createdatabase()
        {
            using (SqlConnection con = new SqlConnection(getconnstring("master")))
            {
                SqlCommand cmd = new SqlCommand("if db_id('rentcardb') is null create database rentcardb", con);
                con.Open();
                cmd.ExecuteNonQuery();
            }

            run(@"if object_id('cars') is null create table cars (
                    id int identity primary key,
                    brand nvarchar(50) not null,
                    model nvarchar(50) not null,
                    caryear int not null,
                    plate nvarchar(20) not null unique,
                    dailyprice decimal(10,2) not null,
                    isavailable bit not null default 1)");

            run(@"if object_id('customers') is null create table customers (
                    id int identity primary key,
                    fullname nvarchar(100) not null,
                    phone nvarchar(20),
                    licenseno nvarchar(30) not null)");

            run(@"if object_id('rentals') is null create table rentals (
                    id int identity primary key,
                    carid int not null references cars(id),
                    customerid int not null references customers(id),
                    startdate date not null,
                    enddate date not null,
                    totalprice decimal(10,2) not null,
                    isreturned bit not null default 0)");

            // boşdursa bir neçə nümunə məlumat
            if ((int)value("select count(*) from cars") == 0)
            {
                run(@"insert into cars (brand, model, caryear, plate, dailyprice) values
                        (N'Toyota', N'Camry', 2020, N'10-AA-123', 70),
                        (N'Hyundai', N'Elantra', 2019, N'99-BB-456', 55),
                        (N'Kia', N'Rio', 2018, N'77-CC-789', 40),
                        (N'Mercedes', N'E200', 2021, N'90-DD-321', 150)");
            }
            if ((int)value("select count(*) from customers") == 0)
            {
                run(@"insert into customers (fullname, phone, licenseno) values
                        (N'Xanım Məmmədova', N'050-111-22-33', N'AZE1234567'),
                        (N'Aydan Məmmədli', N'055-444-55-66', N'AZE7654321'),
                        (N'Fatimə Mövsümova', N'070-777-88-99', N'AZE5551234')");
            }
        }
    }
}
