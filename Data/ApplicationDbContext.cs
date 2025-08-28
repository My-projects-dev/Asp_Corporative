using Asp_Corporative.Models;
using Asp_Corporative.Utilities;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Logging;

namespace Asp_Corporative.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {

        }

        public DbSet<Admin> Admins { get; set; }
        public DbSet<About> Abouts { get; set; }
        public DbSet<Blog> Blogs { get; set; }
        public DbSet<Category> Categories { get; set; }
        public DbSet<Comment> Comments { get; set; }
        public DbSet<Chart> Charts { get; set; }
        public DbSet<CustomerReview> CustomerReviews { get; set; }
        public DbSet<Faq> Faqs { get; set; }
        public DbSet<Intention> Intentions { get; set; }
        public DbSet<Offer> Offers { get; set; }
        public DbSet<Portfolio> Portfolios { get; set; }
        public DbSet<Section> Sections { get; set; }
        public DbSet<Service> Services { get; set; }
        public DbSet<Setting> Settings { get; set; }
        public DbSet<Slider> Sliders { get; set; }
        public DbSet<Team> Teams { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Category>()
                .HasIndex(c => c.Name)
                .IsUnique();

            modelBuilder.Entity<Service>()
                .HasIndex(c => c.Slug)
                .IsUnique();

            modelBuilder.Entity<Blog>()
                .HasIndex(c => c.Slug)
                .IsUnique();

            modelBuilder.Entity<Team>()
                .HasIndex(c => c.Slug)
                .IsUnique();

            modelBuilder.Entity<About>().HasQueryFilter(b => b.DeletedAt == null);
            modelBuilder.Entity<Blog>().HasQueryFilter(b => b.DeletedAt == null);
            modelBuilder.Entity<Category>().HasQueryFilter(b => b.DeletedAt == null);
            modelBuilder.Entity<Comment>().HasQueryFilter(b => b.DeletedAt == null);
            modelBuilder.Entity<Chart>().HasQueryFilter(b => b.DeletedAt == null);
            modelBuilder.Entity<CustomerReview>().HasQueryFilter(b => b.DeletedAt == null);
            modelBuilder.Entity<Faq>().HasQueryFilter(b => b.DeletedAt == null);
            modelBuilder.Entity<Intention>().HasQueryFilter(b => b.DeletedAt == null);
            modelBuilder.Entity<Offer>().HasQueryFilter(b => b.DeletedAt == null);
            modelBuilder.Entity<Portfolio>().HasQueryFilter(b => b.DeletedAt == null);
            modelBuilder.Entity<Section>().HasQueryFilter(b => b.DeletedAt == null);
            modelBuilder.Entity<Service>().HasQueryFilter(b => b.DeletedAt == null);
            modelBuilder.Entity<Setting>().HasQueryFilter(b => b.DeletedAt == null);
            modelBuilder.Entity<Slider>().HasQueryFilter(b => b.DeletedAt == null);
            modelBuilder.Entity<Team>().HasQueryFilter(b => b.DeletedAt == null);
        }

        public override int SaveChanges()
        {
            FormatSlugs();
            return base.SaveChanges();
        }

        public override async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        {
            FormatSlugs();

            var entries = ChangeTracker
                .Entries()
                .Where(e => e.Entity is IBaseEntity && (
                        e.State == EntityState.Added
                        || e.State == EntityState.Modified));

            foreach (var entityEntry in entries)
            {
                var entity = (IBaseEntity)entityEntry.Entity;

                if (entityEntry.State == EntityState.Added)
                {
                    entity.CreatedAt = DateTime.Now;
                    entity.UpdatedAt = DateTime.Now;
                }
                else if (entityEntry.State == EntityState.Modified)
                {
                    entity.UpdatedAt = DateTime.Now;

                    entityEntry.Property("CreatedAt").IsModified = false;
                }
            }

            return await base.SaveChangesAsync(cancellationToken);
        }

        private void FormatSlugs()
        {
            var entries = ChangeTracker.Entries<IHasSlug>()
                .Where(e => e.State == EntityState.Added || e.State == EntityState.Modified);

            foreach (var entry in entries)
            {
                var entity = entry.Entity;
                if (!string.IsNullOrWhiteSpace(entity.Slug))
                {
                    entity.Slug = SlugHelper.GenerateSlug(entity.Slug);
                }
            }
        }
    }
}