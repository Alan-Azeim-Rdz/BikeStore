using BikeStore.Models;

using Microsoft.AspNetCore.Mvc;

using Microsoft.EntityFrameworkCore;

using System.Linq;

using System.Threading.Tasks;

using static BikeStore.Models.BikeProductViewModel;


namespace BikeStore.Controllers

{

    public class BikesController : Controller

    {

        private readonly TestHtmlContext _context;


        public BikesController(TestHtmlContext context)

        {

            _context = context;

        }


        public async Task<IActionResult> Index()

        {

            // La lógica de unión (JOIN) de las 3 tablas ocurre aquí

            var inventory = await _context.ProductionProducts

                .Include(p => p.Brand)    // Une la Tabla 1 (Brands)

                .Include(p => p.Category) // Une la Tabla 2 (Categories)

                .Select(p => new BikeProductViewModel

                {

                    ProductName = p.ProductName,

                    BrandName = p.Brand.BrandName,

                    CategoryName = p.Category.CategoryName,

                    ListPrice = p.ListPrice,

                    ModelYear = p.ModelYear

                })

                .ToListAsync();


            // Pasamos la lista procesada a la Vista

            return View(inventory);

        }

    }

}