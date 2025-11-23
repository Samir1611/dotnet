namespace SimpleInterestApp.Models
{
    public class SimpleInterest
    {
        public decimal Principal { get; set; }
        public decimal Rate { get; set; } // in percent
        public decimal Time { get; set; } // in years

        public decimal Interest => (Principal * Rate * Time) / 100;
    }
}