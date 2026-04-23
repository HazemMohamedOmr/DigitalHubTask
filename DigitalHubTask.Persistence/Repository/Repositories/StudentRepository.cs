using DigitalHubTask.Application.Abstractions.Presistence.Repositories;
using DigitalHubTask.Domian.Models.Students;
using DigitalHubTask.Presistence.Data;

namespace DigitalHubTask.Presistence.Repository.Repositories
{
    public class StudentRepository : BaseRepository<Student, string>, IStudentRepository
    {
        private readonly ApplicationDbContext _context;
        public StudentRepository(ApplicationDbContext context) : base(context)
        {
            _context = context ?? throw new ArgumentNullException(nameof(context));
        }
    }
}
