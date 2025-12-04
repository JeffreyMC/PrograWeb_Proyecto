using Mascotas.Models;
using Microsoft.EntityFrameworkCore;

namespace Mascotas.Data
{
    public class MascotasContext : DbContext
    {
            public MascotasContext(DbContextOptions<MascotasContext> options)
                : base(options)
            { }

            public DbSet<Mascota> Mascotas { get; set; }
            public DbSet<Cliente> Clientes { get; set; }
        }
    }

