using AGDataRewards.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AGDataRewards.Infrastructure.Persistence.Configurations;

public class EventConfiguration : IEntityTypeConfiguration<Event>
{
    public void Configure(EntityTypeBuilder<Event> builder)
    {
        builder.ToTable("Events");

        builder.HasKey(e => e.Id);

        builder.Property(e => e.Name)
            .HasMaxLength(200)
            .IsRequired();

        builder.Property(e => e.Description)
            .HasMaxLength(1000);

        builder.Property(e => e.EventDate)
            .IsRequired();

        builder.Property(e => e.DefaultPoints)
            .IsRequired();

        builder.Property(e => e.IsActive)
            .IsRequired();

        builder.Property(e => e.CreatedBy)
            .HasMaxLength(255)
            .IsRequired();

        builder.Property(e => e.UpdatedBy)
            .HasMaxLength(255);

        builder.HasIndex(e => e.EventDate);
        builder.HasIndex(e => e.IsActive);

        builder.HasMany(e => e.PointTransactions)
            .WithOne(pt => pt.Event)
            .HasForeignKey(pt => pt.EventId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
