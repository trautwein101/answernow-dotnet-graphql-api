using AnswerNowLite.Data.Entities;
using Microsoft.EntityFrameworkCore;

namespace AnswerNowLite.Data.Context
{
    public class AppDbContext : DbContext
    {

        public AppDbContext(DbContextOptions<AppDbContext> options) 
            : base(options)
        {

        }

        public DbSet<QuestionEntity> Questions { get; set; } = null!;
        public DbSet<UserEntity> Users { get; set; } = null!;

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // -----------------------------
            // User
            // -----------------------------
            modelBuilder.Entity<UserEntity>(entity =>
            {
                entity.ToTable("users");

                entity.HasKey(u => u.Id);

                entity.Property(u => u.UserName)
                    .IsRequired()
                    .HasMaxLength(100);

                entity.Property(u => u.DisplayName)
                    .IsRequired()
                    .HasMaxLength(150);

                entity.Property(u => u.Email)
                    .IsRequired()
                    .HasMaxLength(200);

                entity.Property(u => u.Role)
                    .IsRequired();

                entity.Property(u => u.IsActive)
                    .IsRequired();

                entity.Property(u => u.DateCreated)
                    .IsRequired()
                    .HasDefaultValueSql("now()");

                entity.Property(u => u.DateUpdated)
                    .IsRequired();
            });


            // -----------------------------
            // Question
            // -----------------------------
            modelBuilder.Entity<QuestionEntity>(entity =>
            {
                entity.ToTable("questions");

                entity.HasKey(q => q.Id);

                entity.Property(q => q.Title)
                    .IsRequired()
                    .HasMaxLength(200);

                entity.Property(q => q.Body)
                    .IsRequired();

                entity.Property(q => q.UserId)
                    .IsRequired();

                entity.Property(q => q.IsFlagged)
                    .IsRequired();

                entity.Property(q => q.IsDeleted)
                    .IsRequired();

                entity.Property(q => q.DateCreated)
                    .IsRequired()
                    .HasDefaultValueSql("now()");

                entity.Property(q => q.DateUpdated)
                    .IsRequired();

            });


            // -----------------------------
            // Seed users for development
            // -----------------------------
            modelBuilder.Entity<UserEntity>().HasData(
                new UserEntity
                {
                    Id = 1,
                    UserName = "dev.admin",
                    DisplayName = "Dev Admin",
                    Email = "dev.admin@local.test",
                    Role = Data.Enums.UserRole.Admin,
                    IsActive = true,
                    DateCreated = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc),
                    DateUpdated = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc)
                },
                new UserEntity
                {
                    Id = 2,
                    UserName = "dev.user",
                    DisplayName = "Dev User",
                    Email = "dev.user@local.test",
                    Role = Data.Enums.UserRole.User,
                    IsActive = true,
                    DateCreated = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc),
                    DateUpdated = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc)
                }
            );

        }

    }
}
