using Microsoft.EntityFrameworkCore;

namespace Argeez.Data.Context
{
    public class CoreDomainDbContext(DbContextOptions<CoreDomainDbContext> options) : DbContext(options)
    {
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
        }
    }
}
