using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Data.Configurations;

public class TicketTypeConfiguration : IEntityTypeConfiguration<TicketType>
{
    public void Configure(EntityTypeBuilder<TicketType> builder)
    {
        builder.Property(x => x.Name).IsRequired().HasMaxLength(100);
        builder.Property(x => x.Price).HasColumnType("decimal(10,2)");
        builder.HasOne(x => x.Event).WithMany(x => x.TicketTypes).HasForeignKey(x => x.EventId)
            .OnDelete(DeleteBehavior.Cascade);
        builder.ToTable(t =>
        {
            t.HasCheckConstraint("CK_TicketType_Quantity", "\"Quantity\" >= 0");
            t.HasCheckConstraint("CK_TicketType_Sold", "\"SoldCount\" <= \"Quantity\"");
        });
    }
}
