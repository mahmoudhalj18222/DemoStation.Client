using System;
using System.Collections.Generic;
using System.Text;

namespace DemoStation.Core
{
    public class PriceFule
    {
        public int Id { get; set; }
        public string TypeFule { get; set; } = string.Empty;

        public decimal PricePerLiter { get; set; }
    }
}
