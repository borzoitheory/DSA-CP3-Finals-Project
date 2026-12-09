using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Entity = BanaagClinicManagement.DatabaseSyst.Entity_Classes;

namespace BanaagClinicManagement.DatabaseSyst.AppDbContextClasses
{
    public class AppDbContext : DbContext
    {
        public DbSet<Entity.Account> Accounts => Set<Entity.Account>();
        public DbSet<Entity.StudentEHR> StudentEHRs => Set<Entity.StudentEHR>();
        public DbSet<Entity.EmergencyPlan> EmergencyPlans => Set<Entity.EmergencyPlan>();
        public DbSet<Entity.OutpatientRecord> OutpatientRecords => Set<Entity.OutpatientRecord>();
        public DbSet<Entity.OperationRecord> OperationRecords => Set<Entity.OperationRecord>();
        public DbSet<Entity.HospitalizationRecord> HospitalizationRecords => Set<Entity.HospitalizationRecord>();
        public DbSet<Entity.MedicalHistory> MedicalHistories => Set<Entity.MedicalHistory>();
        public DbSet<Entity.FamilyHistory> FamilyHistories => Set<Entity.FamilyHistory>();
        public DbSet<Entity.MedicationBackground> MedicationBackgrounds => Set<Entity.MedicationBackground>();
        public DbSet<Entity.Calendar> Calendars => Set<Entity.Calendar>();
        public DbSet<Entity.Event> Events => Set<Entity.Event>();
        public DbSet<Entity.Reminder> Reminders => Set<Entity.Reminder>();
        public DbSet<Entity.Feedback> Feedbacks => Set<Entity.Feedback>();
        public DbSet<Entity.Inventory> Inventories => Set<Entity.Inventory>();
        public DbSet<Entity.Item> Items => Set<Entity.Item>();
        public DbSet<Entity.Category> Categories => Set<Entity.Category>();
        public DbSet<Entity.Supplier> Suppliers => Set<Entity.Supplier>();
        public DbSet<Entity.Stock> Stocks => Set<Entity.Stock>();
        public DbSet<Entity.Order> Orders => Set<Entity.Order>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            ConfigureAccount(modelBuilder);
            ConfigureStudentEHR(modelBuilder);
            ConfigureCalendarAndEvents(modelBuilder);
            ConfigureInventoryAndOrders(modelBuilder);
        }

        private static void ConfigureAccount(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Entity.Account>(entity =>
            {
                entity.HasIndex(e => e.UserName).IsUnique();
                entity.HasQueryFilter(e => e.DeletedAt == null);
            });
        }

        private static void ConfigureStudentEHR(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Entity.StudentEHR>(entity =>
            {
                entity.HasMany(s => s.EmergencyPlans)
                      .WithOne(e => e.StudentEHR)
                      .HasForeignKey(e => e.StudentEHRID)
                      .OnDelete(DeleteBehavior.Cascade);

                entity.HasMany(s => s.OutpatientRecords)
                      .WithOne(o => o.StudentEHR)
                      .HasForeignKey(o => o.StudentEHRID)
                      .OnDelete(DeleteBehavior.Cascade);

                entity.HasMany(s => s.OperationRecords)
                      .WithOne(o => o.StudentEHR)
                      .HasForeignKey(o => o.StudentEHRID)
                      .OnDelete(DeleteBehavior.Cascade);

                entity.HasMany(s => s.HospitalizationRecords)
                      .WithOne(h => h.StudentEHR)
                      .HasForeignKey(h => h.StudentEHRID)
                      .OnDelete(DeleteBehavior.Cascade);

                entity.HasMany(s => s.MedicalHistories)
                      .WithOne(m => m.StudentEHR)
                      .HasForeignKey(m => m.StudentEHRID)
                      .OnDelete(DeleteBehavior.Cascade);

                entity.HasMany(s => s.FamilyHistories)
                      .WithOne(f => f.StudentEHR)
                      .HasForeignKey(f => f.StudentEHRID)
                      .OnDelete(DeleteBehavior.Cascade);

                entity.HasMany(s => s.MedicationBackgrounds)
                      .WithOne(m => m.StudentEHR)
                      .HasForeignKey(m => m.StudentEHRID)
                      .OnDelete(DeleteBehavior.Cascade);
            });
        }

        private static void ConfigureCalendarAndEvents(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Entity.Calendar>(entity =>
            {
                entity.HasMany(c => c.Events)
                      .WithOne(e => e.Calendar)
                      .HasForeignKey(e => e.CalendarID)
                      .OnDelete(DeleteBehavior.Cascade);
            });

            modelBuilder.Entity<Entity.Event>(entity =>
            {
                entity.HasMany(e => e.Reminders)
                      .WithOne(r => r.Event)
                      .HasForeignKey(r => r.EventID)
                      .OnDelete(DeleteBehavior.Cascade);
            });
        }

        private static void ConfigureInventoryAndOrders(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Entity.Inventory>(entity =>
            {
                entity.HasMany(inv => inv.Items)
                      .WithOne(item => item.Inventory)
                      .HasForeignKey(item => item.InventoryID)
                      .OnDelete(DeleteBehavior.SetNull);
            });

            modelBuilder.Entity<Entity.Category>(entity =>
            {
                entity.HasMany(cat => cat.Items)
                      .WithOne(item => item.Category)
                      .HasForeignKey(item => item.CategoryID)
                      .OnDelete(DeleteBehavior.SetNull);
            });

            modelBuilder.Entity<Entity.Supplier>(entity =>
            {
                entity.HasMany(sup => sup.Items)
                      .WithOne(item => item.Supplier)
                      .HasForeignKey(item => item.SupplierID)
                      .OnDelete(DeleteBehavior.SetNull);

                entity.HasMany(sup => sup.Orders)
                      .WithOne(ord => ord.Supplier)
                      .HasForeignKey(ord => ord.SupplierID)
                      .OnDelete(DeleteBehavior.Restrict);
            });

            modelBuilder.Entity<Entity.Item>(entity =>
            {
                entity.Property(i => i.ItemUnitPrice)
                      .HasPrecision(18, 2);

                entity.HasMany(i => i.Stocks)
                      .WithOne(s => s.Item)
                      .HasForeignKey(s => s.ItemID)
                      .OnDelete(DeleteBehavior.Cascade);

                entity.HasMany(i => i.Orders)
                      .WithOne(o => o.Item)
                      .HasForeignKey(o => o.ItemID)
                      .OnDelete(DeleteBehavior.Restrict);
            });
        }

        public override int SaveChanges()
        {
            ApplyAuditTimestamps();
            return base.SaveChanges();
        }

        public override Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        {
            ApplyAuditTimestamps();
            return base.SaveChangesAsync(cancellationToken);
        }

        private void ApplyAuditTimestamps()
        {
            DateTime now = DateTime.UtcNow;

            foreach (var entry in ChangeTracker.Entries<Entity.Account>())
            {
                if (entry.State == EntityState.Added)
                {
                    if (entry.Entity.CreatedAt == default) entry.Entity.CreatedAt = now;
                    entry.Entity.UpdatedAt = now;
                }
                else if (entry.State == EntityState.Modified)
                {
                    entry.Entity.UpdatedAt = now;
                }
            }

            foreach (var entry in ChangeTracker.Entries<Entity.Calendar>())
            {
                if (entry.State == EntityState.Added && entry.Entity.CreatedAt == default)
                {
                    entry.Entity.CreatedAt = now;
                }
            }

            foreach (var entry in ChangeTracker.Entries<Entity.Event>())
            {
                if (entry.State == EntityState.Added)
                {
                    if (entry.Entity.CreatedAt == default) entry.Entity.CreatedAt = now;
                    entry.Entity.UpdatedAt = now;
                }
                else if (entry.State == EntityState.Modified)
                {
                    entry.Entity.UpdatedAt = now;
                }
            }

            foreach (var entry in ChangeTracker.Entries<Entity.Stock>())
            {
                if (entry.State == EntityState.Added)
                {
                    if (entry.Entity.CreatedAt == default) entry.Entity.CreatedAt = now;
                    entry.Entity.UpdatedAt = now;
                }
                else if (entry.State == EntityState.Modified)
                {
                    entry.Entity.UpdatedAt = now;
                }
            }
        }

        public AppDbContext()
        {
        }

        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
                string connectionString =
                    "Server=(localdb)\\MSSQLLocalDB;Database=Banaag_DB;Trusted_Connection=True;TrustServerCertificate=True;";

                optionsBuilder.UseSqlServer(connectionString, sqlOptions =>
                {
                    sqlOptions.EnableRetryOnFailure(
                        maxRetryCount: 5,
                        maxRetryDelay: TimeSpan.FromSeconds(10),
                        errorNumbersToAdd: null);
                });
            }
        }
    }
}