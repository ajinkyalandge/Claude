using AGDataRewards.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AGDataRewards.Infrastructure.Persistence.Configurations;

public class PointTransactionConfiguration : IEntityTypeConfiguration<PointTransaction>
{
    public void Configure(EntityTypeBuilder<PointTransaction> builder)
    {
        builder.ToTable("PointTransactions");

        builder.HasKey(pt => pt.Id);

        builder.Property(pt => pt.UserId)
            .IsRequired();

        builder.Property(pt => pt.Points)
            .IsRequired();

        builder.Property(pt => pt.Type)
            .IsRequired();

        builder.Property(pt => pt.Reason)
            .HasMaxLength(500)
            .IsRequired();

        builder.Property(pt => pt.BalanceAfter)
            .IsRequired();

        builder.Property(pt => pt.CreatedBy)
            .HasMaxLength(255)
            .IsRequired();

        builder.Property(pt => pt.UpdatedBy)
            .HasMaxLength(255);

        builder.HasIndex(pt => pt.UserId);
        builder.HasIndex(pt => pt.EventId);
        builder.HasIndex(pt => pt.Type);
        builder.HasIndex(pt => pt.CreatedAt);

        builder.HasOne(pt => pt.User)
            .WithMany(u => u.PointTransactions)
            .HasForeignKey(pt => pt.UserId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(pt => pt.Event)
            .WithMany(e => e.PointTransactions)
            .HasForeignKey(pt => pt.EventId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(pt => pt.Redemption)
            .WithOne(r => r.PointTransaction)
            .HasForeignKey<PointTransaction>(pt => pt.RedemptionId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
