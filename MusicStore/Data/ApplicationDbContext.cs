using Microsoft.EntityFrameworkCore;
using MusicStore.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity;

namespace MusicStore.Data
{
    public class ApplicationDbContext : IdentityDbContext<IdentityUser>
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) { }

        public DbSet<Musician> Musicians { get; set; }
        public DbSet<Group> Groups { get; set; }
        public DbSet<Style> Styles { get; set; }
        public DbSet<Composition> Compositions { get; set; }
        public DbSet<Disk> Disks { get; set; }
        public DbSet<Customer> Customers { get; set; }
        public DbSet<Purchase> Purchases { get; set; }
        public DbSet<PurchaseDisk> PurchaseDisks { get; set; }
        public DbSet<DiskComposition> DiskCompositions { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Musician - Group many-to-many
            modelBuilder.Entity<Musician>()
                .HasMany(m => m.Groups)
                .WithMany(g => g.Musicians)
                .UsingEntity(j => j.ToTable("MusicianGroups"));

            // Disk - Composition many-to-many
            modelBuilder.Entity<DiskComposition>()
                .HasKey(dc => new { dc.DiskId, dc.CompositionId });

            modelBuilder.Entity<DiskComposition>()
                .HasOne(dc => dc.Disk)
                .WithMany(d => d.DiskCompositions)
                .HasForeignKey(dc => dc.DiskId);

            modelBuilder.Entity<DiskComposition>()
                .HasOne(dc => dc.Composition)
                .WithMany(c => c.DiskCompositions)
                .HasForeignKey(dc => dc.CompositionId);

            // PurchaseDisk composite key
            modelBuilder.Entity<PurchaseDisk>()
                .HasKey(pd => new { pd.PurchaseId, pd.DiskId });

            modelBuilder.Entity<PurchaseDisk>()
                .HasOne(pd => pd.Purchase)
                .WithMany(p => p.PurchaseDisks)
                .HasForeignKey(pd => pd.PurchaseId);

            modelBuilder.Entity<PurchaseDisk>()
                .HasOne(pd => pd.Disk)
                .WithMany(d => d.PurchaseDisks)
                .HasForeignKey(pd => pd.DiskId);

            // Composition - Style many-to-one
            modelBuilder.Entity<Composition>()
                .HasOne(c => c.Style)
                .WithMany(s => s.Compositions)
                .HasForeignKey(c => c.StyleId)
                .OnDelete(DeleteBehavior.Restrict);

            // Group - Composition one-to-many
            modelBuilder.Entity<Composition>()
                .HasOne(c => c.Group)
                .WithMany(g => g.Compositions)
                .HasForeignKey(c => c.GroupId)
                .OnDelete(DeleteBehavior.SetNull);
        }
    }
}
