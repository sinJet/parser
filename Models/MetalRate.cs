using System;

namespace parserCbRf.Models
{
    public class MetalRate
    {
        public string Name { get; set; }
        public string Code { get; set; }
        public decimal RatePerGram { get; set; }
        public DateTime Date { get; set; }
    }
}