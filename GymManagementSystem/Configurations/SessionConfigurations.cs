using GymManagementSystem.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GymManagementSystem.Configurations
{
    public class SessionConfigurations:IEntityTypeConfiguration<Session>
    {
        public void Configure(EntityTypeBuilder<Session> builder)
        {
            builder.Property(X =>X.CreatedAt).HasDefaultValueSql("GetDate()");

            builder.ToTable(T =>
            {
                T.HasCheckConstraint("Session_CapacityCheck", "Capacity Between 1 And 25");
                T.HasCheckConstraint("Session_StartCheck", "EndDate>StartDate");

            });

            builder.HasOne(S => S.Trainer)
                .WithMany(T => T.Sessions)
                .OnDelete(DeleteBehavior.Restrict);
        }

    }
}
