namespace CalzadoInnovador.Models
{
    // Estado calculado a partir del avance de los procesos asociados a la orden.
    public enum EstadoOrden
    {
        Pendiente,   // Ningún proceso completado
        EnProceso,   // Al menos un proceso completado, pero no todos
        Completada   // Todos los procesos completados
    }
}
