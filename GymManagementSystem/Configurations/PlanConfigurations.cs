using GymManagementSystem.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GymManagementSystem.Configurations
{
    public class PlanConfigurations:IEntityTypeConfiguration<Plan>
    {
        public void Configure(EntityTypeBuilder<Plan> builder)
        {
            builder.Property(X => X.CreatedAt).HasDefaultValueSql("GetDate()");

            builder.ToTable(T =>
            {
                T.HasCheckConstraint("DurationDays_Check", "DurationDays Between 1 And 365");
            });
        }
    }
}
