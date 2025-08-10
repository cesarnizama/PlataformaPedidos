using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace Infrastructure
{
    public class CategoryDbContextFactory: IDesignTimeDbContextFactory<CategoryDbContext>
    {
        public CategoryDbContext CreateDbContext(string[] args)
        {
            var optionsBuilder = new DbContextOptionsBuilder<CategoryDbContext>();
            optionsBuilder.UseSqlServer("Server=DESKTOP-HEDIF7L\\SQLEXPRESS2017;Database=db_ecommerce;User ID=sa;Password=ojbo;TrustServerCertificate=true;");

            return new CategoryDbContext(optionsBuilder.Options);
        }
    }
}
