using Clientes.Models;
using Microsoft.EntityFrameworkCore;

namespace Clientes.Data
{
    public class ClientesContext : DbContext
    {
        public ClientesContext(DbContextOptions<ClientesContext> options)
            : base(options) { }
            
        public DbSet<Cliente> Clientes { get; set; }
    }
}
