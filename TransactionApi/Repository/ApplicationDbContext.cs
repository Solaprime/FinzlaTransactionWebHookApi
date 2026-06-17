using Microsoft.EntityFrameworkCore;
using TransactionApi.Entities;

namespace TransactionApi.Repository
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options) { }

        public DbSet<Transaction> Transactions => Set<Transaction>();
        public DbSet<TransactionSummary> TransactionSummaries => Set<TransactionSummary>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Transaction>()
                .HasIndex(x => x.ExternalTransactionId)
                .IsUnique();
        }
    }
}
