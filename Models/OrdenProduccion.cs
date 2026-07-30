using System.ComponentModel.DataAnnotations;

namespace CalzadoInnovador.Models
{
    // Una orden de producción debe pasar por varios procesos de fabricación.
    public class OrdenProduccion
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "El número de orden es obligatorio.")]
        [StringLength(30, ErrorMessage = "El número de orden no puede superar los 30 caracteres.")]
        [Display(Name = "N° de Orden")]
        public string NumeroOrden { get; set; } = string.Empty;

        [Required(ErrorMessage = "El nombre/modelo del producto es obligatorio.")]
        [StringLength(150, ErrorMessage = "El nombre del producto no puede superar los 150 caracteres.")]
        [Display(Name = "Modelo de zapato")]
        public string NombreProducto { get; set; } = string.Empty;

        [Required(ErrorMessage = "La cantidad a producir es obligatoria.")]
        [Range(1, int.MaxValue, ErrorMessage = "La cantidad a producir debe ser mayor que cero.")]
        [Display(Name = "Cantidad a producir")]
        public int CantidadAProducir { get; set; }

        [Required(ErrorMessage = "La fecha de creación es obligatoria.")]
        [DataType(DataType.Date)]
        [Display(Name = "Fecha de creación")]
        public DateTime FechaCreacion { get; set; } = DateTime.Today;

        [Required(ErrorMessage = "La fecha estimada de entrega es obligatoria.")]
        [DataType(DataType.Date)]
        [Display(Name = "Fecha estimada de entrega")]
        public DateTime FechaEntregaEstimada { get; set; } = DateTime.Today.AddDays(7);

        [StringLength(500, ErrorMessage = "Las observaciones no pueden superar los 500 caracteres.")]
        [Display(Name = "Observaciones")]
        public string? Observaciones { get; set; }

        public ICollection<OrdenProceso> OrdenesProcesos { get; set; } = new List<OrdenProceso>();

        [Display(Name = "Procesos totales")]
        public int TotalProcesos => OrdenesProcesos?.Count ?? 0;

        [Display(Name = "Procesos completados")]
        public int ProcesosCompletados => OrdenesProcesos?.Count(op => op.Completado) ?? 0;

        [Display(Name = "% de avance")]
        public int PorcentajeAvance => TotalProcesos == 0
            ? 0
            : (int)Math.Round((double)ProcesosCompletados / TotalProcesos * 100);

        [Display(Name = "Estado")]
        public EstadoOrden Estado
        {
            get
            {
                if (TotalProcesos == 0 || ProcesosCompletados == 0) return EstadoOrden.Pendiente;
                if (ProcesosCompletados == TotalProcesos) return EstadoOrden.Completada;
                return EstadoOrden.EnProceso;
            }
        }
    }
}
