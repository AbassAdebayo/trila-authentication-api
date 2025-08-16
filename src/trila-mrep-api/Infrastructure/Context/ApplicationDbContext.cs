using Domain.Entities;
using Infrastructure.Extensions;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.Context
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) 
            : base(options) 
        {
            
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyAllConfigurations<ApplicationDbContext>();
            modelBuilder.ConfigureDeletableEntities();

            modelBuilder.Entity<User>().HasData(
            new User(
            Guid.NewGuid(),
            "Admin",
            "Admin",
            "admin@gmail.com",
            "09117690426",
            "AQAAAAEAACcQAAAAEFzbffpj/23GCzuPRzwcllikzEjjWUhDaNmBaTXKWXBs1mS8/BBSdCAZyNtTRjD1CQ==",
            "0b56e1ed-a58b-491f-b847-e5db7d34a63f"
            ));

            modelBuilder.Entity<Role>().HasData(
                new Role(Guid.NewGuid(), "Admin"),
                new Role(Guid.NewGuid(), "Fractioner"),
                new Role(Guid.NewGuid(), "Zero-Up Owner"),
                new Role(Guid.NewGuid(), "Co-Host"),
                new Role(Guid.NewGuid(), "Guest"),
                new Role(Guid.NewGuid(), "Developer")
            );

        }

        public override Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        {
            UpdateSoftDeleteStatuses();
            this.AddAuditInfo();
            return base.SaveChangesAsync(cancellationToken);
        }

        private const string IsDeletedProperty = "IsDeleted";

        private void UpdateSoftDeleteStatuses()
        {
            foreach (var entry in ChangeTracker.Entries())
            {
                switch (entry.State)
                {
                    case EntityState.Added:
                        entry.CurrentValues[IsDeletedProperty] = false;
                        break;
                    case EntityState.Modified:
                        entry.CurrentValues[IsDeletedProperty] = false;
                        break;
                    case EntityState.Deleted:
                        entry.State = EntityState.Modified;
                        entry.CurrentValues[IsDeletedProperty] = true;
                        break;
                }
            }
        }

        public DbSet<User> Users { get; set; }
        public DbSet<Role> Roles { get; set; }
        public DbSet<UserRole> UserRoles { get; set; }
    }
}
