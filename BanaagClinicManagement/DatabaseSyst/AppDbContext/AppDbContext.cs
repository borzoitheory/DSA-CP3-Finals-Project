using BanaagClinicManagement.DatabaseSyst.Entity_Classes;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Data.Entity.Infrastructure;
using Microsoft;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace BanaagClinicManagement.DatabaseSyst.AppDbContext
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options): base(options)
        {

        }

        public DbSet<Account> Accounts => Set<Account>();
        public DbSet<StudentEHR> StudentEHRs => Set<StudentEHR>();
        public DbSet<EmergencyPlan> EmergencyPlans => Set<EmergencyPlan>();
        public DbSet<OutpatientRecord> OutpatientRecords => Set<OutpatientRecord>();
        public DbSet<OperationRecord> OperationRecords => Set<OperationRecord>();
        public DbSet<HospitalizationRecord> HospitalizationRecords => Set<HospitalizationRecord>();
        public DbSet<MedicalHistory> MedicalHistories => Set<MedicalHistory>();
        public DbSet<FamilyHistory> FamilyHistories => Set<FamilyHistory>();
        public DbSet<MedicationBackground> MedicationBackgrounds => Set<MedicationBackground>();
        public DbSet<Calendar> Calendars => Set<Calendar>();
        public DbSet<Event> Events => Set<Event>();
        public DbSet<Reminder> Reminders => Set<Reminder>();
        public DbSet<Feedback> Feedbacks => Set<Feedback>();
        public DbSet<Inventory> Inventories => Set<Inventory>();
        public DbSet<Item> Items => Set<Item>();
        public DbSet<Category> Categories => Set<Category>();
        public DbSet<Supplier> Suppliers => Set<Supplier>();
        public DbSet<Stock> Stocks => Set<Stock>();
        public DbSet<Order> Orders => Set<Order>();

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
            modelBuilder.Entity<Account>(entity =>
            {
                entity.HasIndex(e => e.UserName).IsUnique();
                entity.HasQueryFilter(e => e.DeletedAt == null);
            });
        }

        private static void ConfigureStudentEHR(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<StudentEHR>(entity =>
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
            modelBuilder.Entity<Calendar>(entity =>
            {
                entity.HasMany(c => c.Events)
                      .WithOne(e => e.Calendar)
                      .HasForeignKey(e => e.CalendarID)
                      .OnDelete(DeleteBehavior.Cascade);
            });

            modelBuilder.Entity<Event>(entity =>
            {
                entity.HasMany(e => e.Reminders)
                      .WithOne(r => r.Event)
                      .HasForeignKey(r => r.EventID)
                      .OnDelete(DeleteBehavior.Cascade);
            });
        }

        private static void ConfigureInventoryAndOrders(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Inventory>(entity =>
            {
                entity.HasMany(inv => inv.Items)
                      .WithOne(item => item.Inventory)
                      .HasForeignKey(item => item.InventoryID)
                      .OnDelete(DeleteBehavior.SetNull);
            });

            modelBuilder.Entity<Category>(entity =>
            {
                entity.HasMany(cat => cat.Items)
                      .WithOne(item => item.Category)
                      .HasForeignKey(item => item.CategoryID)
                      .OnDelete(DeleteBehavior.SetNull);
            });

            modelBuilder.Entity<Supplier>(entity =>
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

            modelBuilder.Entity<Item>(entity =>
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

            foreach (var entry in ChangeTracker.Entries<Account>())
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

            foreach (var entry in ChangeTracker.Entries<Calendar>())
            {
                if (entry.State == EntityState.Added && entry.Entity.CreatedAt == default)
                {
                    entry.Entity.CreatedAt = now;
                }
            }

            foreach (var entry in ChangeTracker.Entries<Event>())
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

            foreach (var entry in ChangeTracker.Entries<Stock>())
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
    }
}
