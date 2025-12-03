using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Reservation.Model.Models;

namespace Reservation.Model.Map
{
    public class ReserveMap : IEntityTypeConfiguration<Reserve>
    {
        public void Configure(EntityTypeBuilder<Reserve> builder)
        {
            builder.HasKey(p => p.Id);
            builder.HasOne(p => p.Event).WithMany(p => p.Reservations).HasForeignKey(p => p.EventId).OnDelete(DeleteBehavior.Cascade);
            builder.HasOne(p => p.User).WithMany(p => p.Reservations).HasForeignKey(p => p.UserId).OnDelete(DeleteBehavior.Cascade);

            builder.ToTable(nameof(Reserve));
        }
    }
}