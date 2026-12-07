using System;

namespace royoroggersmack.Models
{

    //DB Tables
    public class Fuels
    {
        public int Id { get; set; }
        public string Name { get; set; } = "";
        public float Price { get; set; }
    }

    public class Products
    {
        public int Id { get; set; }
        public string Name { get; set; } = "";
        public float Price { get; set; }
    }

    public class Sales
    {
        public int Id { get; set; }
        public DateTime Date { get; set; }
        public float Total { get; set; }
    }

    public class SaleItems
    {
        public int Id { get; set; }
        public int SalesId { get; set; }
        public int? FuelId { get; set; }
        public int? ProductId { get; set; }
        public float Qty { get; set; }
        public float UnitPrice { get; set; }
    }


    //Schemas

    public class CartItems
    {
        public int? FuelId { get; set; }
        public int? ProductId { get; set; }
        public string Name { get; set; } = "";
        public float Qty { get; set; }
        public float UnitPrice { get; set; }
        public float Price { get; set; }
    }

}