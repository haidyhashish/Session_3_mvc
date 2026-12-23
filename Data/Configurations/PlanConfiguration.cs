using GymSystem.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GymSystem.Data.Configurations;

public class PlanConfiguration : IEntityTypeConfiguration<Plan>
{
    public void Configure(EntityTypeBuilder<Plan> builder)
    {
        builder.Property(x => x.Name).HasColumnType("varchar(50)").IsRequired();
        builder.Property(x => x.Description).HasColumnType("varchar(200)").IsRequired();
        builder.Property(x => x.Price).HasPrecision(10, 2);

        builder.ToTable(t =>
            t.HasCheckConstraint("CK_Plan_Duration", "[DurationDays] BETWEEN 1 AND 365"));

        builder.HasData(
            new Plan { Id = 1, Name = "Basic Monthly", Description = "Full gym floor access during staffed hours.", DurationDays = 30, Price = 700, IsActive = true },
            new Plan { Id = 2, Name = "Standard Quarterly", Description = "Gym floor + group classes, one free PT session.", DurationDays = 90, Price = 1800, IsActive = true },
            new Plan { Id = 3, Name = "Premium Half-Year", Description = "Unlimited classes, locker and a monthly body scan.", DurationDays = 180, Price = 3200, IsActive = true },
            new Plan { Id = 4, Name = "Annual Elite", Description = "Everything included, 4 PT sessions and guest passes.", DurationDays = 365, Price = 5500, IsActive = true },
            new Plan { Id = 5, Name = "Student Monthly", Description = "Off-peak access for students with a valid ID.", DurationDays = 30, Price = 450, IsActive = false });
    }
}
