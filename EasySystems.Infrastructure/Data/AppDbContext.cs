using EasySystems.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace EasySystems.Infrastructure.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }

    public DbSet<Client> Clients => Set<Client>();

    public DbSet<UserAccount> UserAccounts => Set<UserAccount>();

    public DbSet<EmailVerificationCode> EmailVerificationCodes => Set<EmailVerificationCode>();

    public DbSet<StoreRequest> StoreRequests => Set<StoreRequest>();

    public DbSet<StoreQuestionAnswer> StoreQuestionAnswers => Set<StoreQuestionAnswer>();

    public DbSet<PackagePlan> PackagePlans => Set<PackagePlan>();

    public DbSet<ContactLead> ContactLeads => Set<ContactLead>();

    public DbSet<PricingPackage> PricingPackages => Set<PricingPackage>();

    public DbSet<PricingPackageFeature> PricingPackageFeatures => Set<PricingPackageFeature>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<PackagePlan>()
            .Property(x => x.Price)
            .HasPrecision(18, 2);

        modelBuilder.Entity<PricingPackage>(entity =>
        {
            entity.Property(x => x.Price)
                .HasPrecision(18, 2);

            entity.Property(x => x.OriginalPrice)
                .HasPrecision(18, 2);
        });

        modelBuilder.Entity<StoreRequest>(entity =>
        {
            entity.Property(x => x.PackagePrice)
                .HasPrecision(18, 2);

            entity.Property(x => x.OriginalPackagePrice)
                .HasPrecision(18, 2);
        });

        modelBuilder.Entity<PricingPackageFeature>()
            .HasOne(x => x.PricingPackage)
            .WithMany(x => x.Features)
            .HasForeignKey(x => x.PricingPackageId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<PricingPackage>().HasData(
            new PricingPackage
            {
                Id = 1,
                Name = "Starter",
                Description = "Perfect for new small businesses starting online.",
                Price = 4900,
                OriginalPrice = null,
                Currency = "kr",
                IsVisible = true,
                IsFeatured = false,
                ShowOriginalPrice = false,
                ShowDiscount = false,
                BadgeText = "",
                ShowBadge = false,
                ButtonText = "Choose Starter",
                SortOrder = 1
            },
            new PricingPackage
            {
                Id = 2,
                Name = "Business",
                Description = "For businesses ready to sell seriously online.",
                Price = 9900,
                OriginalPrice = null,
                Currency = "kr",
                IsVisible = true,
                IsFeatured = true,
                ShowOriginalPrice = false,
                ShowDiscount = false,
                BadgeText = "Most Popular",
                ShowBadge = true,
                ButtonText = "Choose Business",
                SortOrder = 2
            },
            new PricingPackage
            {
                Id = 3,
                Name = "Premium",
                Description = "For brands that want a premium full solution.",
                Price = 19900,
                OriginalPrice = null,
                Currency = "kr",
                IsVisible = true,
                IsFeatured = false,
                ShowOriginalPrice = false,
                ShowDiscount = false,
                BadgeText = "",
                ShowBadge = false,
                ButtonText = "Choose Premium",
                SortOrder = 3
            }
        );

        modelBuilder.Entity<PricingPackageFeature>().HasData(

            new PricingPackageFeature
            {
                Id = 1,
                PricingPackageId = 1,
                Text = "Modern landing store",
                IsVisible = true,
                SortOrder = 1
            },
            new PricingPackageFeature
            {
                Id = 2,
                PricingPackageId = 1,
                Text = "Up to 10 products",
                IsVisible = true,
                SortOrder = 2
            },
            new PricingPackageFeature
            {
                Id = 3,
                PricingPackageId = 1,
                Text = "Mobile friendly",
                IsVisible = true,
                SortOrder = 3
            },
            new PricingPackageFeature
            {
                Id = 4,
                PricingPackageId = 1,
                Text = "Contact / order form",
                IsVisible = true,
                SortOrder = 4
            },
            new PricingPackageFeature
            {
                Id = 5,
                PricingPackageId = 1,
                Text = "Basic SEO setup",
                IsVisible = true,
                SortOrder = 5
            },
            new PricingPackageFeature
            {
                Id = 6,
                PricingPackageId = 1,
                Text = "7 days delivery",
                IsVisible = true,
                SortOrder = 6
            },

            new PricingPackageFeature
            {
                Id = 7,
                PricingPackageId = 2,
                Text = "Full online store",
                IsVisible = true,
                SortOrder = 1
            },
            new PricingPackageFeature
            {
                Id = 8,
                PricingPackageId = 2,
                Text = "Up to 75 products",
                IsVisible = true,
                SortOrder = 2
            },
            new PricingPackageFeature
            {
                Id = 9,
                PricingPackageId = 2,
                Text = "Payment integration",
                IsVisible = true,
                SortOrder = 3
            },
            new PricingPackageFeature
            {
                Id = 10,
                PricingPackageId = 2,
                Text = "Categories & filters",
                IsVisible = true,
                SortOrder = 4
            },
            new PricingPackageFeature
            {
                Id = 11,
                PricingPackageId = 2,
                Text = "Multi-language option",
                IsVisible = true,
                SortOrder = 5
            },
            new PricingPackageFeature
            {
                Id = 12,
                PricingPackageId = 2,
                Text = "14 days delivery",
                IsVisible = true,
                SortOrder = 6
            },
            new PricingPackageFeature
            {
                Id = 13,
                PricingPackageId = 2,
                Text = "Priority support",
                IsVisible = true,
                SortOrder = 7
            },

            new PricingPackageFeature
            {
                Id = 14,
                PricingPackageId = 3,
                Text = "Advanced custom store",
                IsVisible = true,
                SortOrder = 1
            },
            new PricingPackageFeature
            {
                Id = 15,
                PricingPackageId = 3,
                Text = "Unlimited products",
                IsVisible = true,
                SortOrder = 2
            },
            new PricingPackageFeature
            {
                Id = 16,
                PricingPackageId = 3,
                Text = "Premium UI/UX design",
                IsVisible = true,
                SortOrder = 3
            },
            new PricingPackageFeature
            {
                Id = 17,
                PricingPackageId = 3,
                Text = "Advanced features",
                IsVisible = true,
                SortOrder = 4
            },
            new PricingPackageFeature
            {
                Id = 18,
                PricingPackageId = 3,
                Text = "Speed optimization",
                IsVisible = true,
                SortOrder = 5
            },
            new PricingPackageFeature
            {
                Id = 19,
                PricingPackageId = 3,
                Text = "Growth strategy",
                IsVisible = true,
                SortOrder = 6
            },
            new PricingPackageFeature
            {
                Id = 20,
                PricingPackageId = 3,
                Text = "VIP support",
                IsVisible = true,
                SortOrder = 7
            }
        );
    }
}