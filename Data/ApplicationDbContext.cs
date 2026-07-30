using CalzadoInnovador.Models;
using Microsoft.EntityFrameworkCore;

namespace CalzadoInnovador.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<OrdenProduccion> OrdenesProduccion { get; set; }
        public DbSet<ProcesoFabricacion> ProcesosFabricacion { get; set; }
        public DbSet<OrdenProceso> OrdenesProcesos { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // ---- Tabla puente OrdenProceso: clave primaria compuesta ----
            // Esto es lo que impide, a nivel de base de datos, que un mismo
            // proceso se repita para la misma orden (regla de negocio).
            modelBuilder.Entity<OrdenProceso>()
                .HasKey(op => new { op.OrdenProduccionId, op.ProcesoFabricacionId });

            modelBuilder.Entity<OrdenProceso>()
                .HasOne(op => op.OrdenProduccion)
                .WithMany(o => o.OrdenesProcesos)
                .HasForeignKey(op => op.OrdenProduccionId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<OrdenProceso>()
                .HasOne(op => op.ProcesoFabricacion)
                .WithMany(p => p.OrdenesProcesos)
                .HasForeignKey(op => op.ProcesoFabricacionId)
                .OnDelete(DeleteBehavior.Cascade);

            // ---- Índices únicos ----
            modelBuilder.Entity<OrdenProduccion>()
                .HasIndex(o => o.NumeroOrden)
                .IsUnique();

            modelBuilder.Entity<ProcesoFabricacion>()
                .HasIndex(p => p.Nombre)
                .IsUnique();

            // ---- Datos semilla (opcional, facilita las pruebas) ----
            modelBuilder.Entity<ProcesoFabricacion>().HasData(
                new ProcesoFabricacion { Id = 1, Nombre = "Corte", Descripcion = "Corte de piezas de cuero/tela", DuracionEstimadaHoras = 2 },
                new ProcesoFabricacion { Id = 2, Nombre = "Costura", Descripcion = "Unión de piezas cortadas", DuracionEstimadaHoras = 3 },
                new ProcesoFabricacion { Id = 3, Nombre = "Ensamblado", Descripcion = "Ensamble de suela y corte", DuracionEstimadaHoras = 2.5m },
                new ProcesoFabricacion { Id = 4, Nombre = "Control de calidad", Descripcion = "Inspección final del producto", DuracionEstimadaHoras = 1 },
                new ProcesoFabricacion { Id = 5, Nombre = "Empaque", Descripcion = "Empaque para distribución", DuracionEstimadaHoras = 0.5m }
            );
        }
    }
}
