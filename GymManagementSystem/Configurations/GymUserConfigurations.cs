using GymManagementSystem.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GymManagementSystem.Configurations
{
    public class GymUserConfigurations<T> : IEntityTypeConfiguration<T> where T: GymUser
    {
        public void Configure(EntityTypeBuilder<T> builder)
        {
            builder.Property(X => X.Name)
                 .HasColumnType("varchar")
                 .HasMaxLength(50);

            builder.Property(X => X.Phone)
                 .HasColumnType("varchar")
                 .HasMaxLength(11);

            builder.HasIndex(X => X.Email).IsUnique();
            builder.HasIndex(X => X.Phone).IsUnique();

            builder.ComplexProperty(X =>X.Address);

            builder.ToTable(T =>
            {
                T.HasCheckConstraint("Email_FormatCheck", "Email like'_%@_%._%'");

                T.HasCheckConstraint("Phone_FormatCheck", "Len(Phone) = 11 And (Phone Like '010%' Or Phone Like '011%' Or Phone Like '012%' Or Phone Like '015%')");

            });
            


             
        }
    }
}
