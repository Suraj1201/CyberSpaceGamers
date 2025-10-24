using System.Collections.Generic;
using MyWeb.Models.ViewModels;
using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using MyWeb.Models;

namespace MyWeb.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;

        public HomeController(ILogger<HomeController> logger)
        {
            _logger = logger;
        }

        public IActionResult Index(string? search, string? genre, string? sort, int page = 1)
        {
            var all = new List<ProductCardVM>
    {
        new() { Id=1, Name="Game One",  Price=39.99m, Rating=4.8, ImageUrl="/img/sample/game1.jpg", ShortDescription="Action adventure" },
        new() { Id=2, Name="Game Two",  Price=29.99m, Rating=4.6, ImageUrl="/img/sample/game2.jpg", ShortDescription="RPG" },
        new() { Id=3, Name="Game Three",Price=19.99m, Rating=4.5, ImageUrl="/img/sample/game3.jpg", ShortDescription="Indie" },
        new() { Id=4, Name="Game Four", Price=49.99m, Rating=4.7, ImageUrl="/img/sample/game4.jpg", ShortDescription="Shooter" },
        new() { Id=5, Name="Game Five", Price=24.99m, Rating=4.2, ImageUrl="/img/sample/game5.jpg", ShortDescription="Family" },
        new() { Id=6, Name="Game Six",  Price=59.99m, Rating=4.9, ImageUrl="/img/sample/game6.jpg", ShortDescription="Blockbuster" },
    };

            var vm = new HomeIndexVM
            {
                Search = search,
                Genre = genre,
                Sort = sort,
                Genres = new[] { "Action", "RPG", "Adventure", "Strategy", "Indie" },
                Products = all,
                Page = page,
                TotalPages = 2
            };

            return View(vm);
        }
        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
