using System;

namespace rentacar.data
{
    public class rental : entity
    {
        public int carid { get; set; }
        public int customerid { get; set; }
        public DateTime startdate { get; set; }
        public DateTime enddate { get; set; }
        public decimal totalprice { get; set; }
        public bool isreturned { get; set; }
        public string carname { get; set; }
        public string customername { get; set; }
    }
}
