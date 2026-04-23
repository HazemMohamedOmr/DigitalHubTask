using DigitalHubTask.Domain.Constants;
using DigitalHubTask.Domian.Models.ApplicationUsers;
using DigitalHubTask.Domian.Models.Students;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DigitalHubTask.Presistence.Configurations
{
    internal class ApplicationUserConfig : IEntityTypeConfiguration<ApplicationUser>
    {
        public void Configure(EntityTypeBuilder<ApplicationUser> entity)
        {
            entity.ToTable("Users");

            entity.HasDiscriminator<string>("UserType")
                .HasValue<Student>(RoleConstants.Student);
        }
    }
}
