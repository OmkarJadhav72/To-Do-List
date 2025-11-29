using Microsoft.EntityFrameworkCore;

namespace To_Do_List.Data
{
    public class ApplicationDbContext: DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {
            
        }
        public DbSet<To_Do_List.Models.List> Lists { get; set; }
    }
}
