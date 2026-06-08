using Microsoft.EntityFrameworkCore;
using MementoVault.Models;

namespace MementoVault.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {
        }

        // Veritabanındaki tabloların olacak
        public DbSet<MemoryItem> MemoryItems { get; set; }
        public DbSet<EmotionTag> EmotionTags { get; set; }
    }
}