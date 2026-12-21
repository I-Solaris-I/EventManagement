using EventManagement.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
namespace EventManagement.Infrastructure.Persistence.Configuration
{
    public sealed class UserConfiguration : IEntityTypeConfiguration<User>
    {
        public void Configure(EntityTypeBuilder<User> builder)
        {
            builder.ToTable("users");
            builder.HasKey(a => a.Id);
            builder.Property(a => a.Id).HasColumnName("id").ValueGeneratedNever();
            builder.Property(a => a.Login).HasColumnName("login").IsRequired();
            builder.HasIndex(a => a.Login).IsUnique();
            builder.Property(a => a.PasswordHash).HasColumnName("password_hash").IsRequired();
            builder.Property(e => e.Role).HasColumnName("role").HasConversion<string>();
         }
    }
}
