using System;

namespace InventoryApp.Models
{
    public class Device
    {
        public string ModelName { get; set; }
        public DateTime PurchaseDate { get; set; }
        public double Price { get; set; }

        protected const int ShelfLife = 3;

        public bool IsExpired =>
            (DateTime.Now - PurchaseDate).TotalDays >= ShelfLife * 365;

        public int RemainingYears =>
            Math.Max(0, ShelfLife - (int)((DateTime.Now - PurchaseDate).TotalDays / 365));
    }
}