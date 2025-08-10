using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Infrastructure
{
    public class CategoryDbContext : DbContext
    {
        public CategoryDbContext(DbContextOptions options) : base(options)
        {
        }
        public DbSet<Categoria> tbl_categoria { get; set; }
        public DbSet<Producto> tbl_producto { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Categoria>().HasKey(c => c.IdCategoria);
            modelBuilder.Entity<Categoria>().Property(c => c.NomCategoria).IsRequired().HasMaxLength(255);
            modelBuilder.Entity<Categoria>().Property(c => c.DescCategoria).HasMaxLength(250);

            modelBuilder.Entity<Producto>().HasKey(c => c.IdProducto);
            modelBuilder.Entity<Producto>().Property(c => c.NombreProducto).IsRequired().HasMaxLength(50);
            modelBuilder.Entity<Producto>().Property(c => c.DescripcionProducto).HasMaxLength(250);




        }
    }
}
