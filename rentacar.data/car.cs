namespace rentacar.data
{
    public class car : entity
    {
        public string brand { get; set; }
        public string model { get; set; }
        public int caryear { get; set; }
        public string plate { get; set; }
        public decimal dailyprice { get; set; }
        public bool isavailable { get; set; }
        public string fullname
        {
            get { return brand + " " + model + " (" + plate + ") - " + dailyprice + " AZN"; }
        }

        public decimal gettotal(int days)
        {
            return days * dailyprice;
        }
    }
}
