using CalzadoInnovador.Data;
using CalzadoInnovador.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CalzadoInnovador.Controllers
{
    public class ProcesosFabricacionController : Controller
    {
        private readonly ApplicationDbContext _context;

        public ProcesosFabricacionController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: ProcesosFabricacion
        public async Task<IActionResult> Index()
        {
            var procesos = await _context.ProcesosFabricacion
                .Include(p => p.OrdenesProcesos)
                .OrderBy(p => p.Nombre)
                .ToListAsync();
            return View(procesos);
        }

        // GET: ProcesosFabricacion/Create
        public IActionResult Create()
        {
            return View(new ProcesoFabricacion());
        }

        // POST: ProcesosFabricacion/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(ProcesoFabricacion proceso)
        {
            await ValidarNombreDuplicado(proceso);

            if (ModelState.IsValid)
            {
                _context.Add(proceso);
                await _context.SaveChangesAsync();
                TempData["Mensaje"] = $"El proceso \"{proceso.Nombre}\" fue creado correctamente.";
                return RedirectToAction(nameof(Index));
            }
            return View(proceso);
        }

        // GET: ProcesosFabricacion/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var proceso = await _context.ProcesosFabricacion.FindAsync(id);
            if (proceso == null) return NotFound();

            return View(proceso);
        }

        // POST: ProcesosFabricacion/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, ProcesoFabricacion proceso)
        {
            if (id != proceso.Id) return NotFound();

            await ValidarNombreDuplicado(proceso);

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(proceso);
                    await _context.SaveChangesAsync();
                    TempData["Mensaje"] = $"El proceso \"{proceso.Nombre}\" fue actualizado correctamente.";
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!_context.ProcesosFabricacion.Any(p => p.Id == proceso.Id)) return NotFound();
                    throw;
                }
                return RedirectToAction(nameof(Index));
            }
            return View(proceso);
        }

        // GET: ProcesosFabricacion/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var proceso = await _context.ProcesosFabricacion
                .Include(p => p.OrdenesProcesos)
                .FirstOrDefaultAsync(p => p.Id == id);
            if (proceso == null) return NotFound();

            return View(proceso);
        }

        // POST: ProcesosFabricacion/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var proceso = await _context.ProcesosFabricacion
                .Include(p => p.OrdenesProcesos)
                .FirstOrDefaultAsync(p => p.Id == id);

            if (proceso == null) return RedirectToAction(nameof(Index));

            if (proceso.OrdenesProcesos.Any())
            {
                TempData["Error"] = $"No se puede eliminar \"{proceso.Nombre}\" porque está asociado a una o más órdenes de producción.";
                return RedirectToAction(nameof(Index));
            }

            _context.ProcesosFabricacion.Remove(proceso);
            await _context.SaveChangesAsync();
            TempData["Mensaje"] = $"El proceso \"{proceso.Nombre}\" fue eliminado correctamente.";
            return RedirectToAction(nameof(Index));
        }

        // Regla de negocio: no se permiten procesos duplicados con el mismo nombre.
        private async Task ValidarNombreDuplicado(ProcesoFabricacion proceso)
        {
            var existe = await _context.ProcesosFabricacion
                .AnyAsync(p => p.Id != proceso.Id && p.Nombre.ToLower() == proceso.Nombre.ToLower());

            if (existe)
            {
                ModelState.AddModelError(nameof(proceso.Nombre), "Ya existe un proceso con este nombre.");
            }
        }
    }
}
