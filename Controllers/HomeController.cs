using CalzadoInnovador.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CalzadoInnovador.Controllers
{
    public class HomeController : Controller
    {
        private readonly ApplicationDbContext _context;

        public HomeController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            ViewBag.TotalOrdenes = await _context.OrdenesProduccion.CountAsync();
            ViewBag.TotalProcesos = await _context.ProcesosFabricacion.CountAsync();

            var ordenes = await _context.OrdenesProduccion
                .Include(o => o.OrdenesProcesos)
                .ToListAsync();

            ViewBag.OrdenesCompletadas = ordenes.Count(o => o.Estado == Models.EstadoOrden.Completada);
            ViewBag.OrdenesEnProceso = ordenes.Count(o => o.Estado == Models.EstadoOrden.EnProceso);
            ViewBag.OrdenesPendientes = ordenes.Count(o => o.Estado == Models.EstadoOrden.Pendiente);

            return View();
        }

        public IActionResult Error()
        {
            return View();
        }
    }
}
