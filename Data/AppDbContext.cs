using Microsoft.EntityFrameworkCore;
using giaphadongho.Models;

namespace giaphadongho.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<Person> People => Set<Person>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Cấu hình Person
            modelBuilder.Entity<Person>(entity =>
            {
                entity.HasKey(e => e.Id);

                entity.Property(e => e.Name)
                    .IsRequired()
                    .HasMaxLength(100);

                entity.Property(e => e.BirthDate)
                    .IsRequired();

                entity.Property(e => e.ParentId)
                    .IsRequired(false);

                // Quan hệ cha-con
                entity.HasOne(e => e.Parent)
                    .WithMany(e => e.Children)
                    .HasForeignKey(e => e.ParentId)
                    .OnDelete(DeleteBehavior.SetNull); // Nếu xóa cha/mẹ, set ParentId = null

                // Index để tối ưu tìm kiếm
                entity.HasIndex(e => e.Name);
                entity.HasIndex(e => e.ParentId);
            });
        }
    }
}
