using DigitalHubTask.Domian.Models.Courses;
using DigitalHubTask.Domian.Models.Students;
using DigitalHubTask.SharedKernel;

namespace DigitalHubTask.Domian.Models.Enrollments
{
    public class Enrollment : BaseEntity<Guid>
    {
        public string StudentId { get; set; }
        public Student? Student { get; set; }
        public Guid CourseId { get; set; }
        public Course? Course { get; set; }
    }
}
