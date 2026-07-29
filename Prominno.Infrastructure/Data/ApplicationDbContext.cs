using Microsoft.EntityFrameworkCore;
using Prominno.Domain.Entities;
using Prominno.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Prominno.Infrastructure.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<User> Users => Set<User>();

        public DbSet<Product> Products => Set<Product>();

        public DbSet<Brand> Brands => Set<Brand>();

        public DbSet<Skill> Skills => Set<Skill>();

        public DbSet<SellerSkill> SellerSkills => Set<SellerSkill>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<SellerSkill>()
                .HasKey(x => new
                {
                    x.SellerId,
                    x.SkillId
                });

            modelBuilder.Entity<SellerSkill>()
                .HasOne(x => x.Seller)
                .WithMany(x => x.SellerSkills)
                .HasForeignKey(x => x.SellerId);

            modelBuilder.Entity<SellerSkill>()
                .HasOne(x => x.Skill)
                .WithMany(x => x.SellerSkills)
                .HasForeignKey(x => x.SkillId);

            modelBuilder.Entity<Brand>()
      .Property(x => x.Price)
      .HasPrecision(18, 2);

            modelBuilder.Entity<User>().HasData(
    new User
    {
        Id = 1,
        Name = "System Admin",
        Email = "admin@prominno.com",
        MobileNumber = "9999999999",
        Country = "India",
        State = "Maharashtra",
        PasswordHash = BCrypt.Net.BCrypt.HashPassword("Admin@123"),
        Role = UserRole.Admin,
          CreatedOn = new DateTime(2026, 7, 30),
        CreatedBy = "System",
        IsActive = true,
        IsDeleted = false
    });

            modelBuilder.Entity<Skill>().HasData(
     new Skill
     {
         Id = 1,
         Name = "ASP.NET Core",
         CreatedOn = DateTime.UtcNow,
         CreatedBy = "System",
         IsActive = true,
         IsDeleted = false
     },
     new Skill
     {
         Id = 2,
         Name = "SQL Server",
         CreatedOn = DateTime.UtcNow,
         CreatedBy = "System",
         IsActive = true,
         IsDeleted = false
     },
     new Skill
     {
         Id = 3,
         Name = "Angular",
         CreatedOn = DateTime.UtcNow,
         //CreatedBy = "System",
         IsActive = true,
         IsDeleted = false
     },
     new Skill
     {
         Id = 4,
         Name = "React",
         CreatedOn = DateTime.UtcNow,
         CreatedBy = "System",
         IsActive = true,
         IsDeleted = false
     },
     new Skill
     {
         Id = 5,
         Name = "Azure",
         CreatedOn = DateTime.UtcNow,
         CreatedBy = "System",
         IsActive = true,
         IsDeleted = false
     }
 );
        }

    }
}
