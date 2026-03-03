using Microsoft.EntityFrameworkCore;
namespace ShortcutURL.Server;

public class UrlDbContext : DbContext
{
    DbSet<string> Urls {  get; set; }
 
    public internal override void OnModelCreating(ModelBuilder modelBuilder)
    {
    }
}