using Microsoft.EntityFrameworkCore;

namespace TestPostgres
{
    public class AuthorDbContext: DbContext
    {
        public AuthorDbContext(DbContextOptions<AuthorDbContext> options) : base(options)
        {
        }
        public DbSet<books> books { get; set; }
    }
}
