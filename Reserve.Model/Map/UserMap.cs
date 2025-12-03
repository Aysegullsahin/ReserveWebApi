using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Reservation.Model.Models;

namespace Reservation.Model.Map
{
    public class UserMap : IEntityTypeConfiguration<User>
    {
        public void Configure(EntityTypeBuilder<User> builder)
        {
            builder.HasKey(p => p.Id);
            builder.HasIndex(p => p.Email).IsUnique().HasFilter("\"IsDeleted\" = false AND \"Email\" IS NOT NULL");
            builder.Property(p => p.Name).IsRequired().HasMaxLength(100);

            builder.Property(p => p.Surname).IsRequired().HasMaxLength(100);

            builder.Property(p => p.Email).IsRequired().HasMaxLength(200);
          
            builder.Property(p => p.Password).IsRequired().HasMaxLength(200);

            builder.ToTable(nameof(User));
        }
    }
}