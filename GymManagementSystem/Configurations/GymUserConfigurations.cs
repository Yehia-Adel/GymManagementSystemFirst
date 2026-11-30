using GymManagementSystem.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GymManagementSystem.Configurations
{
    public class GymUserConfigurations<TUser> : IEntityTypeConfiguration<TUser> where TUser : GymUser
    {
        public void Configure(EntityTypeBuilder<TUser> builder)
        {
            builder.Property(U => U.Name).HasColumnType("varchar(50)");
            builder.Property(U => U.Email).HasColumnType("varchar(100)");
            builder.Property(U => U.Phone).HasColumnType("varchar(11)");
            builder.ComplexProperty(U => U.Address);
            builder.ToTable(U =>
            {
                U.HasCheckConstraint("ck_EmailConstraint", "Email like '_%@_%._%' ");
                U.HasCheckConstraint("ck_PhoneConstraint", "Len(Phone)=11 and (Phone like '010% or Phone like '011%' or Phone like '012%' or Phone like '015%')");
            });
            builder.HasIndex(U => U.Email).IsUnique();
            builder.HasIndex(U => U.Phone).IsUnique();
        }
    }
}
