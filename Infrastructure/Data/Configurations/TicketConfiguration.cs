using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Data.Configurations;

public class TicketConfiguration : IEntityTypeConfiguration<Ticket>
{
    public void Configure(EntityTypeBuilder<Ticket> builder)
    {
        builder.Property(x => x.Price).HasColumnType("decimal(10,2)");
        builder.HasIndex(x => x.Code).IsUnique();
        builder.HasOne(x => x.Order).WithMany(x => x.Tickets).HasForeignKey(x => x.OrderId)
            .OnDelete(DeleteBehavior.Cascade);
        builder.HasOne(x => x.TicketType).WithMany(x => x.Tickets).HasForeignKey(x => x.TicketTypeId)
            .OnDelete(DeleteBehavior.Restrict);
        builder.HasOne(x => x.Attendee).WithMany(x => x.Tickets).HasForeignKey(x => x.AttendeeId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
