using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace royoroggersmack.Model
{
    public class Tankning
    {
        public int Id { get; set; }
        public string Fuel { get; set; } = "";
        public float Liters { get; set; }
        public double LiterPrice { get; set; }
        public double Price { get; set; }
        public DateTime Datum { get; set; }

    }
}
