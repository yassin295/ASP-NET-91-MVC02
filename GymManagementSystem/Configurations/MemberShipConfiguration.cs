using GymManagementSystem.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
namespace GymManagementSystem.Configurations
{
    public class MemberShipConfiguration : IEntityTypeConfiguration<MemberShip>
    {
        public void Configure(EntityTypeBuilder<MemberShip> builder)
        {
            builder.HasKey(x => x.Id);
            builder.Property(x => x.CreatedAt).HasDefaultValueSql("GETDATE()");
            builder.HasOne(Ms => Ms.Plan)
                .WithMany(p => p.PlanSubscriptions)
                .HasForeignKey(Ms => Ms.PlanId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(Ms => Ms.Member)
                .WithMany(p => p.MemberShipSubscriptions)
                .HasForeignKey(Ms => Ms.MemberId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.Ignore(x => x.Status);
        }
    }
}
