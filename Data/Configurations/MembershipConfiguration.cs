using GymSystem.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GymSystem.Data.Configurations;

public class MembershipConfiguration : IEntityTypeConfiguration<Membership>
{
    public void Configure(EntityTypeBuilder<Membership> builder)
    {
        builder.Property(x => x.StartDate).HasDefaultValueSql("GETDATE()");
        builder.Ignore(x => x.Status);

        builder.HasOne(x => x.Member)
               .WithMany(m => m.Memberships)
               .HasForeignKey(x => x.MemberId);

        builder.HasOne(x => x.Plan)
               .WithMany(p => p.Memberships)
               .HasForeignKey(x => x.PlanId)
               .OnDelete(DeleteBehavior.Restrict);
    }
}
