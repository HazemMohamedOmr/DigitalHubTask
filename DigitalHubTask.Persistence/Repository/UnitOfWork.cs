using DigitalHubTask.Application.Abstractions.Presistence;
using DigitalHubTask.Application.Abstractions.Presistence.Repositories;
using DigitalHubTask.Domian.Models.ApplicationUsers;
using DigitalHubTask.Presistence.Data;
using DigitalHubTask.Presistence.Repository.Repositories;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;

namespace DigitalHubTask.Presistence.Repository
{
    public class UnitOfWork : IUnitOfWork, IDisposable
    {
        private readonly ApplicationDbContext _context;
        private IDbContextTransaction _transaction;

        public UnitOfWork(ApplicationDbContext context)
        {
            _context = context ?? throw new ArgumentNullException(nameof(context));
        }
        // SqlServer Repositories
        private IRefreshTokenRepository? _refreshTokenRepository;
        private IStudentRepository? _studentRepository;
        private ICourseRepository? _courseRepository;
        private IEnrollmentRepository? _enrollmentRepository;
        private IAuditLogRepository? _auditLogRepository;

        public IRefreshTokenRepository RefreshTokens => _refreshTokenRepository ??= new RefreshTokenRepository(_context);
        public IStudentRepository Students => _studentRepository ??= new StudentRepository(_context);
        public ICourseRepository Courses => _courseRepository ??= new CourseRepository(_context);
        public IEnrollmentRepository Enrollments => _enrollmentRepository ??= new EnrollmentRepository(_context);
        public IAuditLogRepository AuditLogs => _auditLogRepository ??= new AuditLogRepository(_context);

        // Identity Tables
        public DbSet<ApplicationUser> Users => _context.Users;
        public DbSet<IdentityRole> Roles => _context.Roles;
        public DbSet<IdentityUserClaim<string>> UserClaims => _context.UserClaims;
        public DbSet<IdentityUserRole<string>> UserRoles => _context.UserRoles;
        public DbSet<IdentityUserLogin<string>> UserLogins => _context.UserLogins;
        public DbSet<IdentityUserToken<string>> UserTokens => _context.UserTokens;
        public DbSet<IdentityRoleClaim<string>> RoleClaims => _context.RoleClaims;



        // ---------------------- TRANSACTIONS ----------------------

        public async Task BeginTransactionAsync(CancellationToken cancellationToken = default)
        {
            _transaction = await _context.Database.BeginTransactionAsync(cancellationToken);
        }
        public async Task CommitTransactionAsync(CancellationToken cancellationToken = default)
        {
            await _context.SaveChangesAsync(cancellationToken);
            await _transaction.CommitAsync(cancellationToken);
        }
        public async Task RollbackTransactionAsync()
        {
            if (_transaction != null)
            {
                await _transaction.RollbackAsync();
                await _transaction.DisposeAsync();
            }
        }

        public async Task<int> SaveAsync(CancellationToken cancellationToken = default)
        {
            return await _context.SaveChangesAsync(cancellationToken);
        }
        public void Dispose()
        {
            _context.Dispose();
        }
        public void ClearTracking()
        {
            _context.ChangeTracker.Clear();
        }
    }
}
