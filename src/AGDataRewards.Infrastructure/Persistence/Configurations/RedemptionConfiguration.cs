using AGDataRewards.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AGDataRewards.Infrastructure.Persistence.Configurations;

public class RedemptionConfiguration : IEntityTypeConfiguration<Redemption>
{
    public void Configure(EntityTypeBuilder<Redemption> builder)
    {
        builder.ToTable("Redemptions");

        builder.HasKey(r => r.Id);

        builder.Property(r => r.UserId)
            .IsRequired();

        builder.Property(r => r.ProductId)
            .IsRequired();

        builder.Property(r => r.PointsSpent)
            .IsRequired();

        builder.Property(r => r.Status)
            .IsRequired();

        builder.Property(r => r.DeliveryAddress)
            .HasMaxLength(500);

        builder.Property(r => r.TrackingNumber)
            .HasMaxLength(100);

        builder.Property(r => r.ApprovedBy)
            .HasMaxLength(255);

        builder.Property(r => r.CreatedBy)
            .HasMaxLength(255)
            .IsRequired();

        builder.Property(r => r.UpdatedBy)
            .HasMaxLength(255);

        builder.HasIndex(r => r.UserId);
        builder.HasIndex(r => r.ProductId);
        builder.HasIndex(r => r.Status);
        builder.HasIndex(r => r.CreatedAt);

        builder.HasOne(r => r.User)
            .WithMany(u => u.Redemptions)
            .HasForeignKey(r => r.UserId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(r => r.Product)
            .WithMany(p => p.Redemptions)
            .HasForeignKey(r => r.ProductId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
