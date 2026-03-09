using Microsoft.EntityFrameworkCore;
using MvcCubosPractica.Models;

namespace MvcCubosPractica.Data
{
    public class Context : DbContext
    {
        public Context(DbContextOptions<Context> options)
            : base(options) { }

        public DbSet<Cubo> Cubos { get; set; }

        public DbSet<Compra> Compras { get; set; }

    }
}
