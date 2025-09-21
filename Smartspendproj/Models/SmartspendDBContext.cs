using Microsoft.EntityFrameworkCore;

namespace Smartspendproj.Models
{
    public class SmartspendDBContext : DbContext
    {
        public DbSet<Expenses> Expenses { get; set; }

        public SmartspendDBContext(DbContextOptions<SmartspendDBContext> options)
            :base(options) 
        {
                
        }
    }
}
