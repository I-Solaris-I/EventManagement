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
            builder.Property(a => a.Status).HasColumnName("status").HasConversion<string>();
            builder.Property(b => b.CreatedAt).HasColumnName("created_at");
            builder.Property(b => b.ProcessedAt).HasColumnName("processed_at");

        }
    }
}
