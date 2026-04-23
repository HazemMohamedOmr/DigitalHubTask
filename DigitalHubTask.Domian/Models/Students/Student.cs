using DigitalHubTask.Domian.Models.ApplicationUsers;
using DigitalHubTask.Domian.Models.Enrollments;

namespace DigitalHubTask.Domian.Models.Students
{
    public class Student : ApplicationUser
    {
        public ICollection<Enrollment>? Enrollments { get; set; }
    }
}
