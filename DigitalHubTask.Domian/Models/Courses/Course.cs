using DigitalHubTask.Domian.Models.Enrollments;
using DigitalHubTask.SharedKernel;

namespace DigitalHubTask.Domian.Models.Courses
{
    public class Course : BaseEntity<Guid>
    {
        public string Code { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public ICollection<Enrollment>? Enrollments { get; set; }
    }
}
