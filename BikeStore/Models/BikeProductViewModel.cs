namespace BikeStore.Models
{
    public class BikeProductViewModel
    {
        // Datos de la tabla Products
        public string ProductName { get; set; }
        public decimal ListPrice { get; set; }
        public int ModelYear { get; set; }

        // Datos que vendrán de las tablas relacionadas (Brands y Categories)
        public string BrandName { get; set; }
        public string CategoryName { get; set; }
    }
}
