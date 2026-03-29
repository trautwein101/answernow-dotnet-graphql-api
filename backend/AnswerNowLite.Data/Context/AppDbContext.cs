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

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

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

        }

    }
}
