using Microsoft.AspNetCore.Mvc;
using Practico1.Models;

namespace Practico1.Controllers
{
    public class ProductosController : Controller
    {
        // Por ahora no hay conexión a SQLite; se devuelve la vista sin modelo
        // para que muestre los datos de ejemplo hasta conectar la base de datos.
        public IActionResult Index()
        {
            return View();
        }

        // Muestra el formulario para registrar un nuevo producto.
        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        // Vistas temporales con datos de ejemplo mientras se conecta SQLite.
        [HttpGet]
        public IActionResult Details(int id)
        {
            var producto = ObtenerProductoEjemplo(id);
            if (producto is null)
            {
                return NotFound();
            }

            return View(producto);
        }

        [HttpGet]
        public IActionResult Edit(int id)
        {
            var producto = ObtenerProductoEjemplo(id);
            if (producto is null)
            {
                return NotFound();
            }

            return View(producto);
        }

        [HttpGet]
        public IActionResult Delete(int id)
        {
            var producto = ObtenerProductoEjemplo(id);
            if (producto is null)
            {
                return NotFound();
            }

            return View(producto);
        }

        private static Producto? ObtenerProductoEjemplo(int id)
        {
            var ejemplos = new List<Producto>
            {
                new() { Id = 1, Nombre = "Teclado mecánico", Descripcion = "Teclado USB con distribución en español", Precio = 45.00m, Stock = 15 },
                new() { Id = 2, Nombre = "Mouse óptico", Descripcion = "Mouse inalámbrico ergonómico", Precio = 22.50m, Stock = 30 },
                new() { Id = 3, Nombre = "Monitor 24 pulgadas", Descripcion = "Pantalla LED Full HD", Precio = 180.00m, Stock = 8 }
            };

            return ejemplos.FirstOrDefault(p => p.Id == id);
        }
    }
}
