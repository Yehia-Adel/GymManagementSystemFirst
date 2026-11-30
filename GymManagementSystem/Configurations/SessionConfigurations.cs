using GymManagementSystem.Entities;
using Microsoft.EntityFrameworkCore;

namespace GymManagementSystem.Configurations
{
    public class SessionConfigurations : IEntityTypeConfiguration<Session>
    {
        public void Configure(Microsoft.EntityFrameworkCore.Metadata.Builders.EntityTypeBuilder<Session> builder)
        {
            builder.ToTable(S =>
            {
                S.HasCheckConstraint("ck_CapacityConstraint", "Capacity Between 1 and 25");
            });
            builder.Property(S=>S.CreatedAt).HasDefaultValueSql("GETDATE()");
        }
    }
}
