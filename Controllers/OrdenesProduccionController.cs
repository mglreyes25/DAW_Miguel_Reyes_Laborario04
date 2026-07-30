using CalzadoInnovador.Data;
using CalzadoInnovador.Models;
using CalzadoInnovador.Models.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CalzadoInnovador.Controllers
{
    public class OrdenesProduccionController : Controller
    {
        private readonly ApplicationDbContext _context;

        public OrdenesProduccionController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: OrdenesProduccion
        public async Task<IActionResult> Index()
        {
            var ordenes = await _context.OrdenesProduccion
                .Include(o => o.OrdenesProcesos)
                .OrderByDescending(o => o.FechaCreacion)
                .ToListAsync();
            return View(ordenes);
        }

        // GET: OrdenesProduccion/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var orden = await _context.OrdenesProduccion
                .Include(o => o.OrdenesProcesos)
                    .ThenInclude(op => op.ProcesoFabricacion)
                .FirstOrDefaultAsync(o => o.Id == id);

            if (orden == null) return NotFound();

            return View(orden);
        }

        // GET: OrdenesProduccion/Create
        public async Task<IActionResult> Create()
        {
            var vm = new OrdenProduccionFormViewModel
            {
                Orden = new OrdenProduccion(),
                ProcesosDisponibles = await ObtenerProcesosSeleccionables(new List<int>())
            };
            return View(vm);
        }

        // POST: OrdenesProduccion/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(OrdenProduccion orden, int[] procesosSeleccionados)
        {
            await ValidarOrden(orden, procesosSeleccionados);

            if (ModelState.IsValid)
            {
                foreach (var procesoId in procesosSeleccionados.Distinct())
                {
                    orden.OrdenesProcesos.Add(new OrdenProceso
                    {
                        ProcesoFabricacionId = procesoId,
                        Completado = false
                    });
                }

                _context.Add(orden);
                await _context.SaveChangesAsync();
                TempData["Mensaje"] = $"La orden \"{orden.NumeroOrden}\" fue creada correctamente.";
                return RedirectToAction(nameof(Index));
            }

            var vm = new OrdenProduccionFormViewModel
            {
                Orden = orden,
                ProcesosDisponibles = await ObtenerProcesosSeleccionables(procesosSeleccionados?.ToList() ?? new List<int>())
            };
            return View(vm);
        }

        // GET: OrdenesProduccion/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var orden = await _context.OrdenesProduccion
                .Include(o => o.OrdenesProcesos)
                .FirstOrDefaultAsync(o => o.Id == id);

            if (orden == null) return NotFound();

            var seleccionados = orden.OrdenesProcesos.Select(op => op.ProcesoFabricacionId).ToList();

            var vm = new OrdenProduccionFormViewModel
            {
                Orden = orden,
                ProcesosDisponibles = await ObtenerProcesosSeleccionables(seleccionados)
            };
            return View(vm);
        }

        // POST: OrdenesProduccion/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, OrdenProduccion orden, int[] procesosSeleccionados)
        {
            if (id != orden.Id) return NotFound();

            await ValidarOrden(orden, procesosSeleccionados, esEdicion: true);

            if (ModelState.IsValid)
            {
                try
                {
                    var ordenDb = await _context.OrdenesProduccion
                        .Include(o => o.OrdenesProcesos)
                        .FirstOrDefaultAsync(o => o.Id == id);

                    if (ordenDb == null) return NotFound();

                    // Actualiza los campos simples
                    ordenDb.NumeroOrden = orden.NumeroOrden;
                    ordenDb.NombreProducto = orden.NombreProducto;
                    ordenDb.CantidadAProducir = orden.CantidadAProducir;
                    ordenDb.FechaCreacion = orden.FechaCreacion;
                    ordenDb.FechaEntregaEstimada = orden.FechaEntregaEstimada;
                    ordenDb.Observaciones = orden.Observaciones;

                    // Sincroniza los procesos asociados sin perder el estado "Completado"
                    // de los que ya existían.
                    var idsNuevos = procesosSeleccionados.Distinct().ToList();

                    // Elimina los que ya no están seleccionados
                    var aEliminar = ordenDb.OrdenesProcesos
                        .Where(op => !idsNuevos.Contains(op.ProcesoFabricacionId))
                        .ToList();
                    foreach (var op in aEliminar) ordenDb.OrdenesProcesos.Remove(op);

                    // Agrega los nuevos
                    var idsExistentes = ordenDb.OrdenesProcesos.Select(op => op.ProcesoFabricacionId).ToList();
                    foreach (var procesoId in idsNuevos.Except(idsExistentes))
                    {
                        ordenDb.OrdenesProcesos.Add(new OrdenProceso
                        {
                            OrdenProduccionId = ordenDb.Id,
                            ProcesoFabricacionId = procesoId,
                            Completado = false
                        });
                    }

                    await _context.SaveChangesAsync();
                    TempData["Mensaje"] = $"La orden \"{ordenDb.NumeroOrden}\" fue actualizada correctamente.";
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!_context.OrdenesProduccion.Any(o => o.Id == orden.Id)) return NotFound();
                    throw;
                }
                return RedirectToAction(nameof(Index));
            }

            var vm = new OrdenProduccionFormViewModel
            {
                Orden = orden,
                ProcesosDisponibles = await ObtenerProcesosSeleccionables(procesosSeleccionados?.ToList() ?? new List<int>())
            };
            return View(vm);
        }

        // GET: OrdenesProduccion/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var orden = await _context.OrdenesProduccion
                .Include(o => o.OrdenesProcesos)
                    .ThenInclude(op => op.ProcesoFabricacion)
                .FirstOrDefaultAsync(o => o.Id == id);

            if (orden == null) return NotFound();

            return View(orden);
        }

        // POST: OrdenesProduccion/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var orden = await _context.OrdenesProduccion.FindAsync(id);
            if (orden != null)
            {
                _context.OrdenesProduccion.Remove(orden);
                await _context.SaveChangesAsync();
                TempData["Mensaje"] = $"La orden \"{orden.NumeroOrden}\" fue eliminada correctamente.";
            }
            return RedirectToAction(nameof(Index));
        }

        // POST: OrdenesProduccion/ToggleProceso
        // Marca / desmarca un proceso como completado dentro de una orden.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ToggleProceso(int ordenId, int procesoId)
        {
            var relacion = await _context.OrdenesProcesos
                .FirstOrDefaultAsync(op => op.OrdenProduccionId == ordenId && op.ProcesoFabricacionId == procesoId);

            if (relacion == null) return NotFound();

            relacion.Completado = !relacion.Completado;
            relacion.FechaCompletado = relacion.Completado ? DateTime.Now : null;

            await _context.SaveChangesAsync();
            TempData["Mensaje"] = "El estado del proceso fue actualizado.";
            return RedirectToAction(nameof(Details), new { id = ordenId });
        }

        // ---- Helpers ----

        private async Task<List<ProcesoSeleccionable>> ObtenerProcesosSeleccionables(List<int> seleccionados)
        {
            var procesos = await _context.ProcesosFabricacion.OrderBy(p => p.Nombre).ToListAsync();
            return procesos.Select(p => new ProcesoSeleccionable
            {
                ProcesoId = p.Id,
                Nombre = p.Nombre,
                Seleccionado = seleccionados.Contains(p.Id)
            }).ToList();
        }

        // Regla de negocio: la orden debe tener al menos un proceso asociado,
        // y el número de orden no debe repetirse.
        private async Task ValidarOrden(OrdenProduccion orden, int[] procesosSeleccionados, bool esEdicion = false)
        {
            if (procesosSeleccionados == null || procesosSeleccionados.Length == 0)
            {
                ModelState.AddModelError(string.Empty, "La orden debe tener al menos un proceso de fabricación asociado.");
            }

            var numeroDuplicado = await _context.OrdenesProduccion
                .AnyAsync(o => o.Id != orden.Id && o.NumeroOrden.ToLower() == orden.NumeroOrden.ToLower());

            if (numeroDuplicado)
            {
                ModelState.AddModelError(nameof(orden.NumeroOrden), "Ya existe una orden con este número.");
            }

            if (orden.FechaEntregaEstimada < orden.FechaCreacion)
            {
                ModelState.AddModelError(nameof(orden.FechaEntregaEstimada), "La fecha de entrega no puede ser anterior a la fecha de creación.");
            }

            // Los campos de navegación no deben validarse mediante Data Annotations
            ModelState.Remove(nameof(orden.OrdenesProcesos));
        }
    }
}
