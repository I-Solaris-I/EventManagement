using EventManagement.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EventManagement.Infrastructure.Persistence.Configuration
{
    public sealed class BookingConfiguration : IEntityTypeConfiguration<Booking>
    {
        public void Configure(EntityTypeBuilder<Booking> builder)
        {
            builder.ToTable("bookings");
            builder.HasKey(a => a.Id);
            builder.Property(a => a.Id).HasColumnName("id").ValueGeneratedNever();
            builder.Property(a => a.EventId).HasColumnName("event_id");
            builder.Property(a => a.UserId).HasColumnName("user_id");
            builder.Property(a => a.Status).HasColumnName("status").HasConversion<string>();
            builder.Property(b => b.CreatedAt).HasColumnName("created_at");
            builder.Property(b => b.ProcessedAt).HasColumnName("processed_at");
            builder.HasOne(a => a.User).WithMany(a=>a.Bookings).HasForeignKey(a => a.UserId).OnDelete(DeleteBehavior.Cascade);
            builder.HasOne(a => a.Event).WithMany(a => a.Bookings).HasForeignKey(a => a.EventId).OnDelete(DeleteBehavior.Cascade);


        }
    }
}
