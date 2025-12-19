using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace Petsica.Infrastructure.DataBase
{
    public class ApplicationDbContextFactory : IDesignTimeDbContextFactory<ApplicationDbContext>
    {
        public ApplicationDbContext CreateDbContext(string[] args)
        {
            var optionsBuilder = new DbContextOptionsBuilder<ApplicationDbContext>();

            // استخدام Windows Authentication مع قاعدة البيانات PetsicaHangfire
           optionsBuilder.UseSqlServer("Server=.;Database=PetsicaHangfire;Trusted_Connection=True;Encrypt=False");


            return new ApplicationDbContext(optionsBuilder.Options);
        }
    }
}
