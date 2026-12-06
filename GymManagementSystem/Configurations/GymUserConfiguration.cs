using GymManagementSystem.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
namespace GymManagementSystem.Configurations
{
    public class GymUserConfiguration<T> : IEntityTypeConfiguration<T>  where T : GymUser
    {
        public void Configure (EntityTypeBuilder<T> builder)
        {
            builder.Property(X => X.Name).HasColumnType("varchar").HasMaxLength(50);
            builder.Property(X => X.Phone).HasColumnType("varchar").HasMaxLength(11);
            builder.HasIndex(X => X.Email).IsUnique();
            builder.HasIndex(X => X.Phone).IsUnique();
            builder.ToTable(T =>
            {
                T.HasCheckConstraint("Email_FormatCheck", "Email Like '_@_%._%'");
                T.HasCheckConstraint("Phone.FormatCheck", "Len(Phone)=11 And (Phone Like '010%' or Phone Like'011%' or Phone Like '012%' or Phone Like '015%')");
            });
            builder.ComplexProperty(x => x.Address);
        }
    }
}
