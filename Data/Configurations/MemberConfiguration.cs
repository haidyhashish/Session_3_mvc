using GymSystem.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GymSystem.Data.Configurations;

public class MemberConfiguration : GymUserConfiguration<Member>
{
    public override void Configure(EntityTypeBuilder<Member> builder)
    {
        base.Configure(builder);
        builder.Property(x => x.JoinDate).HasDefaultValueSql("GETDATE()");
    }
}
