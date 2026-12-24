using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Data.Configurations;

public class EventConfiguration : IEntityTypeConfiguration<Event>
{
    public void Configure(EntityTypeBuilder<Event> builder)
    {
        builder.Property(x => x.Title).IsRequired().HasMaxLength(100);
        builder.Property(x => x.Description).HasMaxLength(2000);
        builder.Property(x => x.Status).HasConversion<string>().HasMaxLength(20);
        builder.HasOne(x => x.Venue).WithMany(x => x.Events).HasForeignKey(x => x.VenueId)
            .OnDelete(DeleteBehavior.Restrict);
        builder.HasOne(x => x.Organizer).WithMany(x => x.Events).HasForeignKey(x => x.OrganizerId)
            .OnDelete(DeleteBehavior.Restrict);
        builder.HasMany(x => x.Categories).WithMany(x => x.Events)
            .UsingEntity(j => j.ToTable("EventCategories"));
        builder.HasIndex(x => new { x.Status, x.StartDate });
        builder.HasQueryFilter(x => !x.IsDeleted);
        builder.ToTable(t => t.HasCheckConstraint("CK_Event_Dates", "\"EndDate\" > \"StartDate\""));
    }
}
