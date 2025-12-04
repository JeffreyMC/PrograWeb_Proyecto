using Microsoft.EntityFrameworkCore;
using Procedimientos_Mascotas.Models;

namespace Procedimientos_Mascotas.Data
{
    public class ProcedimientosContext : DbContext
    {

        public ProcedimientosContext(DbContextOptions<ProcedimientosContext> options)
            : base(options)
        { }

        public DbSet<Procedimiento> Procedimientos { get; set; }
        public DbSet<TipoConsulta> TiposConsultas { get; set; }
        public DbSet<Cliente> Clientes { get; set; }
        public DbSet<Mascota> Mascotas { get; set; }
        public DbSet<Empleado> Empleados { get; set; }

    }
}
