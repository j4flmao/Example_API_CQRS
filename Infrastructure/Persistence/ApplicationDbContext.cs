namespace Infrastructure.Persistence;

using Domain.Entities;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

public class ApplicationDbContext : IdentityDbContext<AppUser>
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    public DbSet<Category> Categories => Set<Category>();
    public DbSet<Product> Products => Set<Product>();
    public DbSet<Order> Orders => Set<Order>();
    public DbSet<OrderItem> OrderItems => Set<OrderItem>();

    public async Task SeedDataAsync()
    {
        if (Categories.Any()) return;

        var categories = new List<Category>
        {
            new Category { Id = Guid.Parse("11111111-1111-1111-1111-111111111111"), Name = "Electronics", Description = "Electronic devices and accessories", ImageUrl = "https://images.unsplash.com/photo-1498049794564-7780f6c81825?w=400" },
            new Category { Id = Guid.Parse("22222222-2222-2222-2222-222222222222"), Name = "Clothing", Description = "Fashion and apparel", ImageUrl = "https://images.unsplash.com/photo-1445205170230-053b83016050?w=400" },
            new Category { Id = Guid.Parse("33333333-3333-3333-3333-333333333333"), Name = "Books", Description = "Books and literature", ImageUrl = "https://images.unsplash.com/photo-1512820790803-83ca734f794f?w=400" },
            new Category { Id = Guid.Parse("44444444-4444-4444-4444-444444444444"), Name = "Home & Garden", Description = "Home decor and garden supplies", ImageUrl = "https://images.unsplash.com/photo-1485955900006-10f4d324d411?w=400" },
            new Category { Id = Guid.Parse("55555555-5555-5555-5555-555555555555"), Name = "Sports", Description = "Sports equipment and fitness", ImageUrl = "https://images.unsplash.com/photo-1461896836934-774ba3ae1a8f?w=400" }
        };

        Categories.AddRange(categories);
        await SaveChangesAsync();

        var products = new List<Product>
        {
            new Product { Id = Guid.Parse("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa"), Name = "Laptop Pro 15", Description = "High-performance laptop with 15-inch display, 16GB RAM, 512GB SSD", Price = 1299.99m, StockQuantity = 50, ImageUrl = "https://images.unsplash.com/photo-1496181133206-80ce9b88a853?w=400", CategoryId = Guid.Parse("11111111-1111-1111-1111-111111111111") },
            new Product { Id = Guid.Parse("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbbb"), Name = "Wireless Earbuds", Description = "True wireless earbuds with noise cancellation", Price = 199.99m, StockQuantity = 200, ImageUrl = "https://images.unsplash.com/photo-1590658268037-6b12c9a37c9e?w=400", CategoryId = Guid.Parse("11111111-1111-1111-1111-111111111111") },
            new Product { Id = Guid.Parse("cccccccc-cccc-cccc-cccc-cccccccccccc"), Name = "Smartphone X12", Description = "Latest flagship smartphone with advanced camera", Price = 999.99m, StockQuantity = 100, ImageUrl = "https://images.unsplash.com/photo-1511707171634-5f897ff02aa9?w=400", CategoryId = Guid.Parse("11111111-1111-1111-1111-111111111111") },
            new Product { Id = Guid.Parse("dddddddd-dddd-dddd-dddd-dddddddddddd"), Name = "Cotton T-Shirt", Description = "Premium cotton t-shirt, available in multiple colors", Price = 29.99m, StockQuantity = 500, ImageUrl = "https://images.unsplash.com/photo-1521572163474-6864f9cf17ab?w=400", CategoryId = Guid.Parse("22222222-2222-2222-2222-222222222222") },
            new Product { Id = Guid.Parse("eeeeeeee-eeee-eeee-eeee-eeeeeeeeeeee"), Name = "Denim Jeans", Description = "Classic fit denim jeans", Price = 79.99m, StockQuantity = 200, ImageUrl = "https://images.unsplash.com/photo-1542272604-787c96e50b41?w=400", CategoryId = Guid.Parse("22222222-2222-2222-2222-222222222222") },
            new Product { Id = Guid.Parse("ffffffff-ffff-ffff-ffff-ffffffffffff"), Name = "Winter Jacket", Description = "Warm winter jacket with hood", Price = 149.99m, StockQuantity = 100, ImageUrl = "https://images.unsplash.com/photo-1544923246-77307dd628b7?w=400", CategoryId = Guid.Parse("22222222-2222-2222-2222-222222222222") },
            new Product { Id = Guid.Parse("11111112-1111-1111-1111-111111111112"), Name = "Programming Guide", Description = "Complete guide to modern programming", Price = 49.99m, StockQuantity = 150, ImageUrl = "https://images.unsplash.com/photo-1532013604869-9b0843d38b36?w=400", CategoryId = Guid.Parse("33333333-3333-3333-3333-333333333333") },
            new Product { Id = Guid.Parse("22222223-2222-2222-2222-222222222223"), Name = "Novel Collection", Description = "Bestselling novel collection box set", Price = 89.99m, StockQuantity = 75, ImageUrl = "https://images.unsplash.com/photo-1544944470-cf42c2c87a50?w=400", CategoryId = Guid.Parse("33333333-3333-3333-3333-333333333333") },
            new Product { Id = Guid.Parse("33333334-3333-3333-3333-333333333334"), Name = "Garden Tools Set", Description = "Complete garden tools set", Price = 69.99m, StockQuantity = 80, ImageUrl = "https://images.unsplash.com/photo-1416879595882-3373a0480a5b?w=400", CategoryId = Guid.Parse("44444444-4444-4444-4444-444444444444") },
            new Product { Id = Guid.Parse("44444445-4444-4444-4444-444444444445"), Name = "LED Desk Lamp", Description = "Adjustable LED desk lamp", Price = 39.99m, StockQuantity = 120, ImageUrl = "https://images.unsplash.com/photo-1507473885765-e6ed057f269c?w=400", CategoryId = Guid.Parse("44444444-4444-4444-4444-444444444444") },
            new Product { Id = Guid.Parse("55555556-5555-5555-5555-555555555556"), Name = "Yoga Mat", Description = "Premium non-slip yoga mat", Price = 34.99m, StockQuantity = 300, ImageUrl = "https://images.unsplash.com/photo-1601925260368-ae2f83cf8b7f?w=400", CategoryId = Guid.Parse("55555555-5555-5555-5555-555555555555") },
            new Product { Id = Guid.Parse("66666667-6666-6666-6666-666666666667"), Name = "Basketball", Description = "Official size basketball", Price = 29.99m, StockQuantity = 150, ImageUrl = "https://images.unsplash.com/photo-1519861531473-9200262188bf?w=400", CategoryId = Guid.Parse("55555555-5555-5555-5555-555555555555") }
        };

        Products.AddRange(products);
        await SaveChangesAsync();
    }

    public async Task SeedIdentityDataAsync(UserManager<AppUser> userManager, RoleManager<IdentityRole> roleManager)
    {
        if (userManager.Users.Any()) return;

        var adminRole = new IdentityRole("Admin");
        await roleManager.CreateAsync(adminRole);
        var userRole = new IdentityRole("User");
        await roleManager.CreateAsync(userRole);

        var admin = new AppUser
        {
            Id = "admin-user-001",
            UserName = "admin@example.com",
            Email = "admin@example.com",
            FirstName = "Admin",
            LastName = "User",
            CreatedAt = DateTime.UtcNow
        };
        await userManager.CreateAsync(admin, "Admin@123");
        await userManager.AddToRoleAsync(admin, "Admin");

        var regularUser = new AppUser
        {
            Id = "regular-user-001",
            UserName = "john@example.com",
            Email = "john@example.com",
            FirstName = "John",
            LastName = "Doe",
            CreatedAt = DateTime.UtcNow
        };
        await userManager.CreateAsync(regularUser, "User@123");
        await userManager.AddToRoleAsync(regularUser, "User");
    }

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);
        
        builder.Entity<Category>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Name).IsRequired().HasMaxLength(100);
            entity.Property(e => e.Description).HasMaxLength(500);
            entity.Property(e => e.ImageUrl).HasMaxLength(500);
            
            entity.HasMany(e => e.Products)
                .WithOne(p => p.Category)
                .HasForeignKey(p => p.CategoryId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        builder.Entity<Product>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Name).IsRequired().HasMaxLength(200);
            entity.Property(e => e.Description).HasMaxLength(1000);
            entity.Property(e => e.Price).HasColumnType("decimal(18,2)");
            entity.Property(e => e.ImageUrl).HasMaxLength(500);
        });

        builder.Entity<Order>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.OrderNumber).IsRequired().HasMaxLength(50);
            entity.Property(e => e.TotalAmount).HasColumnType("decimal(18,2)");
            
            entity.HasOne(e => e.User)
                .WithMany()
                .HasForeignKey(e => e.UserId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasMany(e => e.OrderItems)
                .WithOne(oi => oi.Order)
                .HasForeignKey(oi => oi.OrderId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        builder.Entity<OrderItem>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.UnitPrice).HasColumnType("decimal(18,2)");
            entity.Property(e => e.Subtotal).HasColumnType("decimal(18,2)");

            entity.HasOne(e => e.Product)
                .WithMany()
                .HasForeignKey(e => e.ProductId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        builder.Entity<AppUser>(entity =>
        {
            entity.Property(e => e.FirstName).HasMaxLength(100);
            entity.Property(e => e.LastName).HasMaxLength(100);
            entity.Property(e => e.AvatarUrl).HasMaxLength(500);
        });
    }
}