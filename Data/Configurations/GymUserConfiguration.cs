using GymSystem.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GymSystem.Data.Configurations;

public abstract class GymUserConfiguration<T> : IEntityTypeConfiguration<T> where T : GymUser
{
    public virtual void Configure(EntityTypeBuilder<T> builder)
    {
        builder.Property(x => x.Name).HasColumnType("varchar(50)").IsRequired();
        builder.Property(x => x.Email).HasColumnType("varchar(100)").IsRequired();
        builder.Property(x => x.Phone).HasColumnType("varchar(11)").IsRequired();

        builder.HasIndex(x => x.Email).IsUnique();
        builder.HasIndex(x => x.Phone).IsUnique();

        var table = typeof(T).Name;
        builder.ToTable(t =>
        {
            t.HasCheckConstraint($"CK_{table}_Email", "[Email] LIKE '_%@_%._%'");
            t.HasCheckConstraint($"CK_{table}_Phone",
                "LEN([Phone]) = 11 AND [Phone] LIKE '01[0125]%' AND [Phone] NOT LIKE '%[^0-9]%'");
        });

        builder.OwnsOne(x => x.Address, a =>
        {
            a.Property(p => p.BuildingNumber).HasColumnName("BuildingNumber");
            a.Property(p => p.Street).HasColumnName("Street").HasColumnType("varchar(50)");
            a.Property(p => p.City).HasColumnName("City").HasColumnType("varchar(50)");
        });
    }
}
