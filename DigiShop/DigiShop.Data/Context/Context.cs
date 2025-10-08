using DigiShop.Data.Products;
using DigiShop.Data.RefreshTokens;
using DigiShop.Data.Sales;
using DigiShop.Data.Setting;
using DigiShop.Data.Users;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DigiShop.Data.Context
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<User> User { get; set; }
        public DbSet<Role> Role { get; set; }
        public DbSet<Permissions> Permissions { get; set; }
        public DbSet<UserRoles> userRoles { get; set; }
        public DbSet<RolePermissions> RolePermissions { get; set; }
 

        public DbSet<Invoice> Invoice { get; set; }


        public DbSet<DiscountCode> DiscountCode { get; set; }
        public DbSet<DownloadToken> DownloadToken { get; set; }
        public DbSet<Order> Order { get; set; }
        public DbSet<OrderItems> OrderItems { get; set; }
        public DbSet<Product> Product { get; set; }
        public DbSet<ProductFile> ProductFile { get; set; }
        public DbSet<Reviews> reviews { get; set; }
        public DbSet<UsedDiscountCode> UsedDiscountCode { get; set; }
        public DbSet<Category> Categories { get; set; }

        public DbSet<RefreshToken> RefreshToken { get; set; }


        public DbSet<AboutUs> AboutUs { get; set; }
        public DbSet<Logo> Logo { get; set; }


        protected override void OnModelCreating(ModelBuilder builder)
        {
            foreach (var Relation in builder.Model.GetEntityTypes().SelectMany(e => e.GetForeignKeys()))
            {
                Relation.DeleteBehavior = DeleteBehavior.NoAction;
            }

            builder.Entity<User>().HasQueryFilter(e => !e.IsDeleted);   
            builder.Entity<Role>().HasQueryFilter(e => !e.IsDeleted);   
            builder.Entity<Permissions>().HasQueryFilter(e => !e.IsDeleted);   
            builder.Entity<UserRoles>().HasQueryFilter(e => !e.IsDeleted);   
            builder.Entity<RolePermissions>().HasQueryFilter(e => !e.IsDeleted);

            builder.Entity<Invoice>().HasQueryFilter(e => !e.IsDeleted);

            builder.Entity<DiscountCode>().HasQueryFilter(e => !e.IsDeleted);
            builder.Entity<DownloadToken>().HasQueryFilter(e => !e.IsDeleted);
            builder.Entity<Order>().HasQueryFilter(e => !e.IsDeleted);
            builder.Entity<OrderItems>().HasQueryFilter(e => !e.IsDeleted);
            builder.Entity<Product>().HasQueryFilter(e => !e.IsDeleted);
            builder.Entity<ProductFile>().HasQueryFilter(e => !e.IsDeleted);
            builder.Entity<Reviews>().HasQueryFilter(e => !e.IsDeleted);
            builder.Entity<UsedDiscountCode>().HasQueryFilter(e => !e.IsDeleted);
            builder.Entity<Category>().HasQueryFilter(e => !e.IsDeleted);

            builder.Entity<Logo>().HasQueryFilter(e => !e.IsDeleted);
            builder.Entity<AboutUs>().HasQueryFilter(e => !e.IsDeleted);
        }

    }
}
