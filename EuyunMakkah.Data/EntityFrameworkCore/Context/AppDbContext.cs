using EuyunMakkah.Domain.Entites;
using Microsoft.EntityFrameworkCore;

namespace EuyunMakkah.Data.EntityFrameworkCore.Context
{
    public class AppDbContext :  DbContext
    {
        public AppDbContext() : base() { }
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<DetectedImage> DetectedImages { get; set; }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);
            base.OnModelCreating(modelBuilder);         
        }
     
    }
}
