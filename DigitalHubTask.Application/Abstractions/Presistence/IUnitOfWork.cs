using DigitalHubTask.Application.Abstractions.Presistence.Repositories;
using DigitalHubTask.Domian.Models.ApplicationUsers;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace DigitalHubTask.Application.Abstractions.Presistence
{
    public interface IUnitOfWork : IDisposable
    {
        public IRefreshTokenRepository RefreshTokens { get; }
        public IStudentRepository Students { get; }
        public ICourseRepository Courses { get; }
        public IEnrollmentRepository Enrollments { get; }
        public IAuditLogRepository AuditLogs { get; }
        DbSet<ApplicationUser> Users { get; }
        DbSet<IdentityRole> Roles { get; }
        DbSet<IdentityUserClaim<string>> UserClaims { get; }
        DbSet<IdentityUserRole<string>> UserRoles { get; }
        DbSet<IdentityUserLogin<string>> UserLogins { get; }
        DbSet<IdentityUserToken<string>> UserTokens { get; }
        DbSet<IdentityRoleClaim<string>> RoleClaims { get; }
        Task<int> SaveAsync(CancellationToken cancellationToken = default);

        // Transactions
        Task BeginTransactionAsync(CancellationToken cancellationToken = default);
        Task CommitTransactionAsync(CancellationToken cancellationToken = default);
        Task RollbackTransactionAsync();
        void ClearTracking();
    }
}
