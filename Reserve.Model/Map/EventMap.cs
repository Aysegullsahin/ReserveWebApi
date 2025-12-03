using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Reservation.Model.Models;

namespace Reservation.Model.Map
{
    public class EventMap : IEntityTypeConfiguration<Event>
    {
        public void Configure(EntityTypeBuilder<Event> builder)
        {
            builder.HasKey(p => p.Id);
            builder.HasIndex(p => new { p.Title, p.StartDate, p.EndDate }).IsUnique()
                .HasFilter("\"IsDeleted\" = false AND \"Title\" IS NOT NULL  AND \"StartDate\" IS NOT NULL  AND \"EndDate\" IS NOT NULL");
            builder.Property(p => p.Title).IsRequired().HasMaxLength(200);
            builder.Property(p => p.Capacity).IsRequired();
            builder.Property(p => p.StartDate).IsRequired();
            builder.Property(p => p.EndDate).IsRequired();

            builder.ToTable(nameof(Event));
        }
    }
}
