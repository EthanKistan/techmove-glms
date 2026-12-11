using Microsoft.EntityFrameworkCore;
namespace ProgAssignment.Models
{


    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
           
    }
        public DbSet<ClientModel> Clients { get; set; }
        public DbSet<ContractModel> Contracts { get; set; }
        public DbSet<ServiceRequestModel> ServiceRequests { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Clients
            modelBuilder.Entity<ClientModel>(entity =>
            {
                entity.HasKey(c => c.ClientId);
                entity.Property(c => c.Name).IsRequired().HasMaxLength(100);
                entity.Property(c => c.ContactDetails).IsRequired().HasMaxLength(100);
                entity.Property(c => c.Region).IsRequired().HasMaxLength(100);
                entity.HasMany(c => c.Contracts).WithOne(cn => cn.ClientModel).HasForeignKey(cn => cn.ClientId).OnDelete(DeleteBehavior.Cascade);
            });

            // Contracts
            modelBuilder.Entity<ContractModel>(entity =>
            {
                entity.HasKey(c => c.ContractId);
                entity.Property(c => c.StartDate).IsRequired();
                entity.Property(c => c.EndDate).IsRequired();
                entity.Property(c => c.ServiceLevel).HasMaxLength(100);
                entity.HasMany(c => c.ServiceRequests).WithOne(sr => sr.ContractModel).HasForeignKey(sr => sr.ContractId).OnDelete(DeleteBehavior.Cascade);
            });

            // ServiceRequests
            modelBuilder.Entity<ServiceRequestModel>(entity =>
            {
                entity.HasKey(s => s.ServiceRequestId);
                entity.Property(s => s.Description).HasMaxLength(255);
                entity.Property(s => s.Cost).HasColumnType("decimal(18,2)");
            });
        }
    }
}