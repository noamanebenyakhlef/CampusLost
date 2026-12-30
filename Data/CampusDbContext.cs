using CampusLost.Models;
using Microsoft.EntityFrameworkCore;

namespace CampusLost.Data
{
    public class CampusDbContext : DbContext
    {
        public CampusDbContext(DbContextOptions<CampusDbContext> options)
            : base(options)
        {
        }

        public DbSet<ObjetSignale> ObjetsSignales { get; set; }
    }
}
