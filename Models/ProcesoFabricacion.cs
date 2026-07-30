using System.ComponentModel.DataAnnotations;

namespace CalzadoInnovador.Models
{
    // Un proceso de fabricación (ej: corte, costura, ensamblado) puede
    // formar parte de múltiples órdenes de producción.
    public class ProcesoFabricacion
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "El nombre del proceso es obligatorio.")]
        [StringLength(100, ErrorMessage = "El nombre no puede superar los 100 caracteres.")]
        [Display(Name = "Nombre del proceso")]
        public string Nombre { get; set; } = string.Empty;

        [StringLength(300, ErrorMessage = "La descripción no puede superar los 300 caracteres.")]
        [Display(Name = "Descripción")]
        public string? Descripcion { get; set; }

        [Required(ErrorMessage = "La duración estimada es obligatoria.")]
        [Range(0.1, 1000, ErrorMessage = "La duración estimada debe ser mayor que 0.")]
        [Display(Name = "Duración estimada (horas)")]
        public decimal DuracionEstimadaHoras { get; set; }

        public ICollection<OrdenProceso> OrdenesProcesos { get; set; } = new List<OrdenProceso>();
    }
}
