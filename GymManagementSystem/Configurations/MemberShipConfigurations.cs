using GymManagementSystem.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GymManagementSystem.Configurations
{
    public class MemberShipConfigurations : IEntityTypeConfiguration<MemberShip>
    {
        public void Configure(EntityTypeBuilder<MemberShip> builder)
        {
            builder.HasKey(X => X.Id);

            builder.Property(X => X.CreatedAt).HasDefaultValueSql("GetDate()");

            builder.HasOne(Ms=>Ms.Plan)
                .WithMany(P=>P.PlanSubscription)
                .HasForeignKey(Ms=>Ms.PlanId)
                .OnDelete(DeleteBehavior.Restrict);


            builder.HasOne(Ms => Ms.Member)
             .WithMany(M => M.MemberSubscriptions)
             .HasForeignKey(Ms => Ms.MemberId)
             .OnDelete(DeleteBehavior.Restrict);


            builder.Ignore(x => x.Status);

        }
    }
}
