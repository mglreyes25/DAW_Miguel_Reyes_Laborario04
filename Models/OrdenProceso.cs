using System.ComponentModel.DataAnnotations;

namespace CalzadoInnovador.Models
{
    // Entidad intermedia (tabla puente) de la relación muchos-a-muchos
    // entre OrdenProduccion y ProcesoFabricacion.
    // Clave primaria compuesta: (OrdenProduccionId, ProcesoFabricacionId)
    // Esto garantiza a nivel de base de datos que un mismo proceso
    // no pueda repetirse dentro de la misma orden.
    public class OrdenProceso
    {
        public int OrdenProduccionId { get; set; }
        public OrdenProduccion? OrdenProduccion { get; set; }

        public int ProcesoFabricacionId { get; set; }
        public ProcesoFabricacion? ProcesoFabricacion { get; set; }

        [Display(Name = "Completado")]
        public bool Completado { get; set; } = false;

        [DataType(DataType.DateTime)]
        [Display(Name = "Fecha de finalización")]
        public DateTime? FechaCompletado { get; set; }
    }
}
