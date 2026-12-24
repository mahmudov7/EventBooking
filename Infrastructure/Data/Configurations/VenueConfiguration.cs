using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Data.Configurations;

public class VenueConfiguration : IEntityTypeConfiguration<Venue>
{
    public void Configure(EntityTypeBuilder<Venue> builder)
    {
        builder.Property(x => x.Name).IsRequired().HasMaxLength(100);
        builder.Property(x => x.Address).IsRequired().HasMaxLength(200);
        builder.Property(x => x.City).IsRequired().HasMaxLength(100);
        builder.HasData(
            new Venue { Id = 1, Name = "Kokhi Borbad", Address = "Ismoili Somoni 26", City = "Dushanbe", Capacity = 2000 },
            new Venue { Id = 2, Name = "Kokhi Arbob", Address = "Arbob 1", City = "Khujand", Capacity = 800 });
    }
}
