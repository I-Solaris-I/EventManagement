using EventManagement.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EventManagement.Context.DataAccess.Configuration
{
    public sealed class EventConfiguration : IEntityTypeConfiguration<Event>
    {
        public void Configure(EntityTypeBuilder<Event> builder)
        {
            builder.ToTable("events");
            builder.HasKey(a => a.Id);

            builder.Property(a => a.Id).HasColumnName("id").ValueGeneratedNever();
            builder.Property(a => a.Title).HasColumnName("title").IsRequired().HasMaxLength(50);
            builder.Property(a => a.StartAt).HasColumnName("start_at");
            builder.Property(e => e.EndAt).HasColumnName("end_at");
            builder.Property(a => a.Description).HasColumnName("description");
            builder.Property(e => e.AvailableSeats).HasColumnName("available_seats");
            builder.Property(a => a.TotalSeats).HasColumnName("total_seats").IsRequired();
            builder.HasMany(a => a.Bookings).WithOne(a => a.Event).HasForeignKey(a => a.EventId).OnDelete(DeleteBehavior.Cascade);

        }
    }
}
