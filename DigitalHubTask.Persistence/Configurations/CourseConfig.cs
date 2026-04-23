using DigitalHubTask.Domian.Models.Courses;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DigitalHubTask.Persistence.Configurations
{
    internal class CourseConfig : IEntityTypeConfiguration<Course>
    {
        public void Configure(EntityTypeBuilder<Course> entity)
        {
            entity.HasKey(c => c.Id);
            entity.HasIndex(c => c.Id);

            entity.HasIndex(c => c.Code).IsUnique();
        }
    }
}
