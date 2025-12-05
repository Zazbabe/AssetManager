namespace AssetManager
{// In this class I define how I want my Asset to look like and what values to hold
    public class Asset
    {
        public string Type;
        public string Brand;
        public string Model;
        public DateTime PurchaseDate;
        public DateTime EndOfLifeDate => PurchaseDate.AddYears(3);
        public decimal Price;

        public Asset(string type, string brand, string model, DateTime purchaseDate, decimal price)
        {
            Type = type;
            Brand = brand;
            Model = model;
            PurchaseDate = purchaseDate;
            Price = price;
        }

    }
}
