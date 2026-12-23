using GymSystem.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GymSystem.Data.Configurations;

public class SessionConfiguration : IEntityTypeConfiguration<Session>
{
    public void Configure(EntityTypeBuilder<Session> builder)
    {
        builder.Property(x => x.Description).HasColumnType("varchar(200)").IsRequired();

        builder.ToTable(t =>
        {
            t.HasCheckConstraint("CK_Session_Capacity", "[Capacity] BETWEEN 1 AND 25");
            t.HasCheckConstraint("CK_Session_Dates", "[EndDate] > [StartDate]");
        });

        builder.HasOne(x => x.Trainer)
               .WithMany(t => t.Sessions)
               .HasForeignKey(x => x.TrainerId)
               .OnDelete(DeleteBehavior.Restrict);
    }
}
