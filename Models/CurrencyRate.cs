using System;

namespace parserCbRf.Models
{
    public class CurrencyRate
    {
        public string Name { get; set; }
        public string Code { get; set; }
        public decimal Rate { get; set; }
        public DateTime Date { get; set; }
        public string Unit { get; set; }
    }
}