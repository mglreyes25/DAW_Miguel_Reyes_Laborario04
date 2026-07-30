namespace CalzadoInnovador.Models.ViewModels
{
    // ViewModel usado en Create/Edit de OrdenProduccion para
    // mostrar la lista de procesos disponibles como casillas de verificación.
    public class OrdenProduccionFormViewModel
    {
        public OrdenProduccion Orden { get; set; } = new OrdenProduccion();
        public List<ProcesoSeleccionable> ProcesosDisponibles { get; set; } = new();
    }

    public class ProcesoSeleccionable
    {
        public int ProcesoId { get; set; }
        public string Nombre { get; set; } = string.Empty;
        public bool Seleccionado { get; set; }
    }
}
