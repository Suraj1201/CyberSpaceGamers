using Microsoft.AspNetCore.Mvc;
using MyWeb.Models.ViewModels;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MyWeb.Controllers
{
    public class ProductsController : Controller
    {
        public IActionResult Index(string? search, string? genre, string? sort, int page = 1)
        {
            // mock data (same images you added under /wwwroot/img/sample)
            var all = new List<ProductCardVM>
            {
                new() { Id=1, Name="Game One",  Price=39.99m, Rating=4.8, ImageUrl="/img/sample/game1.jpg", ShortDescription="Action adventure", Genre="Adventure" },
                new() { Id=2, Name="Game Two",  Price=29.99m, Rating=4.6, ImageUrl="/img/sample/game2.jpg", ShortDescription="RPG classic",      Genre="RPG" },
                new() { Id=3, Name="Game Three",Price=19.99m, Rating=4.5, ImageUrl="/img/sample/game3.jpg", ShortDescription="Indie hit",        Genre="Indie" },
                new() { Id=4, Name="Game Four", Price=49.99m, Rating=4.7, ImageUrl="/img/sample/game4.jpg", ShortDescription="Fast-paced",       Genre="Action" },
                new() { Id=5, Name="Game Five", Price=24.99m, Rating=4.2, ImageUrl="/img/sample/game5.jpg", ShortDescription="Tactical play",    Genre="Strategy" },
                new() { Id=6, Name="Game Six",  Price=59.99m, Rating=4.9, ImageUrl="/img/sample/game6.jpg", ShortDescription="Epic adventure",   Genre="RPG" },
            };

            // filters/sort/paging (simple for now; we’ll enhance in Step 3)
            IEnumerable<ProductCardVM> query = all;

            if (!string.IsNullOrWhiteSpace(genre))
                query = query.Where(p => string.Equals(p.Genre, genre, StringComparison.OrdinalIgnoreCase));

            if (!string.IsNullOrWhiteSpace(search))
            {
                var s = search.Trim();
                query = query.Where(p =>
                    p.Name.Contains(s, StringComparison.OrdinalIgnoreCase) ||
                    (p.ShortDescription?.Contains(s, StringComparison.OrdinalIgnoreCase) ?? false));
            }

            query = sort switch
            {
                "priceAsc" => query.OrderBy(p => p.Price),
                "priceDesc" => query.OrderByDescending(p => p.Price),
                "name" => query.OrderBy(p => p.Name),
                _ => query
            };

            const int pageSize = 6;
            var totalItems = query.Count();
            var totalPages = Math.Max(1, (int)Math.Ceiling(totalItems / (double)pageSize));
            page = Math.Clamp(page, 1, totalPages);
            var items = query.Skip((page - 1) * pageSize).Take(pageSize).ToList();

            var vm = new HomeIndexVM
            {
                Search = search,
                Genre = genre,
                Sort = sort,
                Genres = new[] { "Action", "RPG", "Adventure", "Strategy", "Indie" },
                Products = items,
                Page = page,
                TotalPages = totalPages
            };

            return View(vm);
        }
    }
}