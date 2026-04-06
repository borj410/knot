using KnotBackend.forums.Domain.Model.Aggregates;
using KnotBackend.commerce.Domain.Model.Aggregates;
using KnotBackend.commerce.Domain.Model.Entities;
using KnotBackend.commerce.Domain.Model.ValueObjects;
using KnotBackend.IAM.Domain.Model.Aggregates;
using KnotBackend.notifications.Domain.Model.Aggregates;
using KnotBackend.users.Domain.Model.Aggregates;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata;

namespace KnotBackend.shared.Infrastructure.Persistence.EFC.Configuration
{
    /// <summary>
    /// Main database context for KnotBackend.
    /// Handles model configuration and coordinates database interaction.
    /// </summary>
    public class AppDbContext : DbContext
    {
        // Users
        public DbSet<Identity> Identities { get; set; }
        public DbSet<User> Users { get; set; }
        public DbSet<UserCustomer> UserCustomers { get; set; }
        public DbSet<UserAdmin> UserAdmins { get; set; }
        
        // Forums
        public DbSet<Forum> Forums { get; set; } 
        public DbSet<Post> Posts { get; set; }
        public DbSet<UserForum> UserForums { get; set; }
        public DbSet<PostReaction> PostReactions { get; set; }
        public DbSet<Comment> Comments { get; set; }

        // Commerce
        public DbSet<Product> Products { get; set; }
        public DbSet<CartItem> CartItems { get; set; }
        public DbSet<Review> Reviews { get; set; }
        public DbSet<Order> Orders { get; set; }
        public DbSet<OrderItem> OrderItems { get; set; }
        public DbSet<UserProductPreference> UserProductPreferences { get; set; }

        // Notifications
        public DbSet<Notification> Notifications { get; set; }
        
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }
        
        /// <summary>
        /// Configures the data model used to build the database schema.
        /// </summary>
        /// <param name="modelBuilder">Model builder used to configure database entities and relationships.</param>
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Users
            modelBuilder.Entity<User>(entity =>
            {
                entity.ToTable("users");
                entity.HasKey(u => u.Id);
                entity.Property(u => u.Id).IsRequired().ValueGeneratedOnAdd();
                entity.Property(u => u.Id).Metadata.SetBeforeSaveBehavior(PropertySaveBehavior.Save);
                entity.Property(u => u.Display).IsRequired().HasMaxLength(100);
                entity.Property(u => u.Username).IsRequired().HasMaxLength(50);
                entity.Property(u => u.Email).IsRequired().HasMaxLength(100);
            });

            modelBuilder.Entity<UserCustomer>(entity =>
            {
                entity.ToTable("customers");
                entity.Property(uc => uc.Icon);
                entity.Property(uc => uc.Phrase);
                entity.Property(uc => uc.Subscription);
                entity.Property(uc => uc.Capital)
                    .IsRequired()
                    .HasColumnType("decimal(10, 2)")
                    .HasDefaultValue(0m);

                entity.HasBaseType<User>();
            });

            modelBuilder.Entity<UserAdmin>(entity =>
            {
                entity.ToTable("admins");
                entity.Property(ua => ua.AdminAccess).IsRequired();
                entity.Property(ua => ua.SecurityPin).HasMaxLength(255);
                entity.Property(ua => ua.Capital) 
                    .IsRequired()
                    .HasColumnType("decimal(10, 2)") 
                    .HasDefaultValue(500m);
                entity.HasBaseType<User>();
            });
            
            modelBuilder.Entity<Identity>(entity =>
            {
                entity.ToTable("identities");

                entity.ToTable("Identities");
                entity.HasKey(i => i.Id);
                entity.Property(i => i.Id)
                    .ValueGeneratedOnAdd();

                entity.Property(i => i.UserId)
                    .IsRequired();
                entity.HasIndex(i => i.UserId).IsUnique();

                entity.Property(i => i.UserName)
                    .IsRequired()
                    .HasMaxLength(50);

                entity.OwnsOne(i => i.HashedPassword, ph =>
                {
                    ph.Property(p => p.HashedValue)
                        .HasColumnName("hashed_password")
                        .IsRequired();
                });

                entity.HasIndex(i => i.UserName).IsUnique();
            });
            
            // Forums
            modelBuilder.Entity<Forum>(entity =>
            {
                entity.ToTable("forums");
                entity.HasKey(c => c.Id);
                entity.Property(c => c.Id).IsRequired().ValueGeneratedOnAdd();
                entity.Property(c => c.Name).IsRequired().HasMaxLength(100);
                entity.Property(c => c.Description).IsRequired().HasMaxLength(500);
                entity.Property(c => c.Type)
                      .IsRequired()
                      .HasConversion<string>(); 
                entity.Property(c => c.Image);
                entity.Property(c => c.Banner);

            });

            
            modelBuilder.Entity<Post>(entity =>
            {
                entity.ToTable("posts");
                entity.HasKey(p => p.Id);
                entity.Property(p => p.Id).IsRequired().ValueGeneratedOnAdd();
                entity.Property(p => p.Username).IsRequired().HasMaxLength(50);
                entity.Property(p => p.Content).IsRequired().HasMaxLength(2000);
                entity.Property(p => p.Img);
                entity.Property(p => p.CreatedAt).IsRequired();
                entity.Property(p => p.ForumId).IsRequired();
                entity.Property(p => p.UserId).IsRequired();
                entity.HasOne(p => p.Forum)
                      .WithMany() 
                      .HasForeignKey(p => p.ForumId)
                      .IsRequired()
                      .OnDelete(DeleteBehavior.Cascade); 
                                        entity.HasOne<User>()
                        .WithMany() 
                      .HasForeignKey(p => p.UserId)
                      .IsRequired()
                      .OnDelete(DeleteBehavior.Restrict); 
            });

            
            modelBuilder.Entity<UserForum>(entity =>
            {
                entity.ToTable("user_forums");
                entity.HasKey(uc => new { uc.UserCustomerId, uc.ForumId });

                entity.Property(uc => uc.JoinedDate).IsRequired(); 

                                        entity.HasOne<User>()
                      .WithMany()
                      .HasForeignKey(uc => uc.UserCustomerId)
                      .OnDelete(DeleteBehavior.Cascade); 

                    entity.HasOne<Forum>()
                      .WithMany(c => c.UserForums)
                      .HasForeignKey(uc => uc.ForumId)
                      .OnDelete(DeleteBehavior.Cascade); 
            });
            
                        modelBuilder.Entity<PostReaction>(entity =>
            {
                entity.ToTable("post_reactions");
                entity.HasKey(pr => pr.Id);
                entity.Property(pr => pr.Id).IsRequired().ValueGeneratedOnAdd();
                
                entity.Property(pr => pr.UserId).IsRequired();
                entity.Property(pr => pr.PostId).IsRequired();
                
                entity.Property(pr => pr.Type)
                      .IsRequired()
                      .HasConversion<int>(); 

                entity.Property(pr => pr.UpdatedAt).IsRequired();
                
                entity.HasIndex(pr => new { pr.UserId, pr.PostId }).IsUnique();
                
                entity.HasOne<Post>()
                      .WithMany()
                      .HasForeignKey(pr => pr.PostId)
                      .OnDelete(DeleteBehavior.Cascade);
                
                entity.HasOne<User>()
                    .WithMany()
                    .HasForeignKey(pr => pr.UserId)
                    .OnDelete(DeleteBehavior.Cascade);
            });
            
            modelBuilder.Entity<Comment>(entity =>
            {
                entity.ToTable("comments");
                entity.HasKey(c => c.Id);
                entity.Property(c => c.Id).IsRequired().ValueGeneratedOnAdd();
                
                entity.Property(c => c.PostId).IsRequired();
                entity.Property(c => c.UserId).IsRequired();
                
                entity.Property(c => c.Username).IsRequired().HasMaxLength(50);
                entity.Property(c => c.Content).IsRequired().HasMaxLength(1000);
                
                entity.Property(c => c.CreatedAt).IsRequired();
                
                entity.HasOne<Post>()
                      .WithMany()
                      .HasForeignKey(c => c.PostId)
                      .IsRequired()
                      .OnDelete(DeleteBehavior.Cascade);

                entity.HasOne<User>()
                    .WithMany()
                    .HasForeignKey(c => c.UserId)
                    .IsRequired()
                    .OnDelete(DeleteBehavior.Cascade);
            });

            // Commerce
            modelBuilder.Entity<Product>(entity =>
            {
                entity.ToTable("products");
                entity.HasKey(p => p.Id);
                entity.Property(p => p.Id).IsRequired().ValueGeneratedOnAdd();
                entity.Property(p => p.Name).IsRequired().HasMaxLength(255);
                entity.Property(p => p.Description).IsRequired().HasMaxLength(1000);
                entity.Property(p => p.SellerId).IsRequired();
                entity.Property(p => p.CostPrice).HasColumnType("decimal(10,2)").IsRequired();
                entity.Property(p => p.SalePrice).HasColumnType("decimal(10,2)").IsRequired();
                entity.Property(p => p.Stock).IsRequired();
                entity.Property(p => p.Image).HasMaxLength(1000);
                entity.Property(p => p.Category).HasConversion<string>().IsRequired();
                entity.Property(p => p.IsActive).HasDefaultValue(true);

                entity.HasOne<User>()
                    .WithMany()
                    .HasForeignKey(p => p.SellerId)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasQueryFilter(p => p.IsActive);
            });

            modelBuilder.Entity<CartItem>(entity =>
            {
                entity.ToTable("cart_items");
                entity.HasKey(ci => ci.Id);
                entity.Property(ci => ci.Id).IsRequired().ValueGeneratedOnAdd();
                entity.Property(ci => ci.ProductId).IsRequired();
                entity.Property(ci => ci.UserCustomerId).IsRequired();
                entity.Property(ci => ci.Quantity).IsRequired();

                entity.HasOne<Product>()
                    .WithMany()
                    .HasForeignKey(ci => ci.ProductId)
                    .OnDelete(DeleteBehavior.Cascade);

                entity.HasOne<UserCustomer>()
                    .WithMany()
                    .HasForeignKey(ci => ci.UserCustomerId)
                    .OnDelete(DeleteBehavior.Cascade);
            });

            modelBuilder.Entity<Review>(entity =>
            {
                entity.ToTable("reviews");
                entity.HasKey(r => r.Id);
                entity.Property(r => r.Id).IsRequired().ValueGeneratedOnAdd();
                entity.Property(r => r.ProductId).IsRequired();
                entity.Property(r => r.UserCustomerId).IsRequired();
                entity.Property(r => r.Content).IsRequired().HasMaxLength(5000);
                entity.Property(r => r.Stars).IsRequired();

                entity.HasOne<Product>()
                    .WithMany()
                    .HasForeignKey(r => r.ProductId)
                    .OnDelete(DeleteBehavior.Cascade);

                entity.HasOne<UserCustomer>()
                    .WithMany()
                    .HasForeignKey(r => r.UserCustomerId)
                    .OnDelete(DeleteBehavior.Cascade);
            });

            modelBuilder.Entity<Order>(entity =>
            {
                entity.ToTable("orders");
                entity.HasKey(o => o.Id);
                entity.Property(o => o.Id).IsRequired().ValueGeneratedOnAdd();
                entity.Property(o => o.Code).IsRequired().HasMaxLength(20);
                entity.HasIndex(o => o.Code).IsUnique();
                entity.Property(o => o.UserCustomerId).IsRequired();
                entity.Property(o => o.UserEmail).IsRequired().HasMaxLength(255);
                entity.Property(o => o.UserPhone).IsRequired().HasMaxLength(50);
                entity.Property(o => o.UserFullName).IsRequired().HasMaxLength(255);
                entity.Property(o => o.RecipientName).IsRequired().HasMaxLength(255);
                entity.Property(o => o.IsDelivery).IsRequired();
                entity.Property(o => o.Total).HasColumnType("decimal(10,2)").IsRequired();
                entity.Property(o => o.Date).IsRequired();
                entity.Property(o => o.Status).HasConversion<string>().IsRequired();

                entity.HasOne<UserCustomer>()
                    .WithMany()
                    .HasForeignKey(o => o.UserCustomerId)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasMany(o => o.Items)
                    .WithOne(oi => oi.Order)
                    .HasForeignKey(oi => oi.OrderId)
                    .OnDelete(DeleteBehavior.Cascade);

                entity.Navigation(o => o.Items).UsePropertyAccessMode(PropertyAccessMode.Field);

                entity.OwnsOne(o => o.Shipping, shipping =>
                {
                    shipping.Property(s => s.Address).HasColumnName("shipping_address").HasMaxLength(255);
                    shipping.Property(s => s.City).HasColumnName("shipping_city").HasMaxLength(100);
                    shipping.Property(s => s.District).HasColumnName("shipping_district").HasMaxLength(100);
                    shipping.Property(s => s.Reference).HasColumnName("shipping_reference").HasMaxLength(255);
                });
            });

            modelBuilder.Entity<OrderItem>(entity =>
            {
                entity.ToTable("order_items");
                entity.HasKey(oi => oi.Id);
                entity.Property(oi => oi.Id).IsRequired().ValueGeneratedOnAdd();
                entity.Property(oi => oi.ProductId).IsRequired();
                entity.Property(oi => oi.ProductName).IsRequired().HasMaxLength(255);
                entity.Property(oi => oi.ProductSeller).IsRequired().HasMaxLength(255);
                entity.Property(oi => oi.ProductPrice).HasColumnType("decimal(10,2)").IsRequired();
                entity.Property(oi => oi.ProductImage).HasMaxLength(1000);
                entity.Property(oi => oi.Quantity).IsRequired();
                entity.Property(oi => oi.ItemTotal).HasColumnType("decimal(10,2)").IsRequired();
                entity.Property(oi => oi.OrderId).IsRequired();
            });

            modelBuilder.Entity<UserProductPreference>(entity =>
            {
                entity.ToTable("user_product_preferences");
                entity.HasKey(upp => upp.Id);
                entity.Property(upp => upp.Id).IsRequired().ValueGeneratedOnAdd();
                entity.Property(upp => upp.UserCustomerId).IsRequired();
                entity.Property(upp => upp.ProductId).IsRequired();
                entity.Property(upp => upp.Type).IsRequired().HasConversion<int>();

                entity.HasIndex(upp => new { upp.UserCustomerId, upp.ProductId, upp.Type }).IsUnique();

                entity.HasOne<Product>()
                    .WithMany()
                    .HasForeignKey(upp => upp.ProductId)
                    .OnDelete(DeleteBehavior.Cascade);

                entity.HasOne<UserCustomer>()
                    .WithMany()
                    .HasForeignKey(upp => upp.UserCustomerId)
                    .OnDelete(DeleteBehavior.Cascade);
            });

            modelBuilder.Entity<Notification>(entity =>
            {
                entity.ToTable("notifications");
                entity.HasKey(n => n.Id);
                entity.Property(n => n.Id).IsRequired().ValueGeneratedOnAdd();
                entity.Property(n => n.UserId).IsRequired();
                entity.Property(n => n.CreatedAt).IsRequired();
                entity.Property(n => n.Type).HasConversion<string>().IsRequired();
                entity.Property(n => n.Title).IsRequired().HasMaxLength(255);
                entity.Property(n => n.Content).IsRequired().HasMaxLength(1000);
                entity.Property(n => n.IsRead).IsRequired();
                entity.Property(n => n.IsHidden).IsRequired();

                entity.HasOne<User>()
                    .WithMany()
                    .HasForeignKey(n => n.UserId)
                    .OnDelete(DeleteBehavior.Cascade);
            });
        }

        /// <summary>
        /// Automatically updates 'CreatedAt' and 'UpdatedAt' timestamps during the save process.
        /// </summary>
        public override async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        {
            foreach (var entry in ChangeTracker.Entries()) 
            {
                // Handles timestamping for new entities
                if (entry.State == EntityState.Added && entry.Metadata.FindProperty("CreatedAt") != null)
                {
                    entry.Property("CreatedAt").CurrentValue = DateTime.UtcNow;
                    if (entry.Metadata.FindProperty("UpdatedAt") != null)
                        entry.Property("UpdatedAt").CurrentValue = null;
                }
                
                // Handles timestamping for modified entities
                else if (entry.State == EntityState.Modified && entry.Metadata.FindProperty("UpdatedAt") != null)
                {
                    entry.Property("UpdatedAt").CurrentValue = DateTime.UtcNow;
                }
            }
            return await base.SaveChangesAsync(cancellationToken);
        }
    }
}