using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Practico1.Data;
using Practico1.Models;

namespace Practico1.Controllers
{
    public class ProductosController : Controller
    {
        private readonly AppDbContext _context;

        public ProductosController(AppDbContext context)
        {
            _context = context;
        }

        // Lista todos los productos almacenados en SQLite.
        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var productos = await _context.Productos
                .AsNoTracking()
                .OrderBy(p => p.Id)
                .ToListAsync();

            return View(productos);
        }

        // Muestra el formulario para registrar un nuevo producto.
        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        // Recibe el formulario de creación, valida y guarda en SQLite.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Nombre,Descripcion,Precio,Stock")] Producto producto)
        {
            if (!ModelState.IsValid)
            {
                return View(producto);
            }

            _context.Productos.Add(producto);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        // Muestra los detalles de un producto por ID.
        [HttpGet]
        public async Task<IActionResult> Details(int? id)
        {
            if (id is null)
            {
                return NotFound();
            }

            var producto = await _context.Productos
                .AsNoTracking()
                .FirstOrDefaultAsync(p => p.Id == id);

            if (producto is null)
            {
                return NotFound();
            }

            return View(producto);
        }

        // Muestra el formulario con los datos actuales para editar un producto.
        [HttpGet]
        public async Task<IActionResult> Edit(int? id)
        {
            if (id is null)
            {
                return NotFound();
            }

            var producto = await _context.Productos.FindAsync(id);
            if (producto is null)
            {
                return NotFound();
            }

            return View(producto);
        }

        // Recibe los cambios, valida y actualiza el registro en SQLite.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,Nombre,Descripcion,Precio,Stock")] Producto producto)
        {
            if (id != producto.Id)
            {
                return NotFound();
            }

            if (!ModelState.IsValid)
            {
                return View(producto);
            }

            var productoExistente = await _context.Productos.FindAsync(id);
            if (productoExistente is null)
            {
                return NotFound();
            }

            productoExistente.Nombre = producto.Nombre;
            productoExistente.Descripcion = producto.Descripcion;
            productoExistente.Precio = producto.Precio;
            productoExistente.Stock = producto.Stock;

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        // Muestra la confirmación antes de eliminar un producto.
        [HttpGet]
        public async Task<IActionResult> Delete(int? id)
        {
            if (id is null)
            {
                return NotFound();
            }

            var producto = await _context.Productos
                .AsNoTracking()
                .FirstOrDefaultAsync(p => p.Id == id);

            if (producto is null)
            {
                return NotFound();
            }

            return View(producto);
        }

        // Elimina el producto confirmado de SQLite.
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var producto = await _context.Productos.FindAsync(id);
            if (producto is null)
            {
                return NotFound();
            }

            _context.Productos.Remove(producto);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
    }
}
