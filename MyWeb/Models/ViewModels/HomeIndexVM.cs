using System.Collections.Generic;

namespace MyWeb.Models.ViewModels
{
    public class HomeIndexVM
    {
        public string? Search { get; set; }
        public string? Genre { get; set; }
        public string? Sort { get; set; }  // "priceAsc","priceDesc","name"
        public int Page { get; set; } = 1;
        public int TotalPages { get; set; }

        public IEnumerable<ProductCardVM> Products { get; set; } = new List<ProductCardVM>();
        public IEnumerable<string> Genres { get; set; } = new List<string>();
    }

    public class ProductCardVM
    {
        public int Id { get; set; }
        public string Name { get; set; } = "";
        public string? ShortDescription { get; set; }
        public decimal Price { get; set; }
        public string? ImageUrl { get; set; }
        public double Rating { get; set; } // 0..5
        public string Genre { get; set; } = "";
    }
}