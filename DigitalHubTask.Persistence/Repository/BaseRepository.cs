using DigitalHubTask.Application.Abstractions.Presistence;
using DigitalHubTask.Application.Common.Bases;
using DigitalHubTask.Presistence.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using System.Linq.Expressions;

namespace DigitalHubTask.Presistence.Repository
{
    public class BaseRepository<T, TId> : IRepository<T, TId> where T : class
    {
        private readonly ApplicationDbContext _context;
        private readonly DbSet<T> _dbSet;
        public BaseRepository(ApplicationDbContext context)
        {
            _context = context ?? throw new ArgumentNullException(nameof(context));
            _dbSet = _context.Set<T>();
        }
        public async Task<T?> FindByIdAsync(TId id, CancellationToken cancellationToken = default)
        {
            return await _dbSet.FindAsync(id, cancellationToken);
        }

        public async Task<T?> FirstOrDefaultAsync(Expression<Func<T, bool>> predicate, CancellationToken cancellationToken = default)
        {
            return await _dbSet.FirstOrDefaultAsync(predicate, cancellationToken);
        }

        public async Task<IEnumerable<T>> GetAllAsync(CancellationToken cancellationToken = default)
        {
            return await _dbSet.ToListAsync(cancellationToken);
        }



        // ---------------------- AGGREGATE FUNCTIONS ----------------------

        public async Task<int> CountAsync(Expression<Func<T, bool>>? predicate = null, CancellationToken cancellationToken = default)
        {
            return await (predicate == null ? _dbSet.CountAsync(cancellationToken) : _dbSet.CountAsync(predicate, cancellationToken));
        }

        public async Task<decimal> SumAsync(Expression<Func<T, decimal>> selector,
            Expression<Func<T, bool>>? predicate = null, CancellationToken cancellationToken = default)
        {
            return await (predicate == null ? _dbSet.SumAsync(selector, cancellationToken) : _dbSet.Where(predicate).SumAsync(selector, cancellationToken));
        }

        public async Task<decimal> MaxAsync(Expression<Func<T, decimal>> selector,
            Expression<Func<T, bool>>? predicate = null, CancellationToken cancellationToken = default)
        {
            return await (predicate == null ? _dbSet.MaxAsync(selector, cancellationToken) : _dbSet.Where(predicate).MaxAsync(selector, cancellationToken));
        }

        public async Task<decimal> MinAsync(Expression<Func<T, decimal>> selector,
            Expression<Func<T, bool>>? predicate = null, CancellationToken cancellationToken = default)
        {
            return await (predicate == null ? _dbSet.MinAsync(selector, cancellationToken) : _dbSet.Where(predicate).MinAsync(selector, cancellationToken));
        }

        public async Task<decimal> AverageAsync(Expression<Func<T, decimal>> selector,
            Expression<Func<T, bool>>? predicate = null, CancellationToken cancellationToken = default)
        {
            return await (predicate == null
                ? _dbSet.AverageAsync(selector, cancellationToken)
                : _dbSet.Where(predicate).AverageAsync(selector, cancellationToken));
        }

        // ---------------------- LOGICAL OPERATIONS ----------------------

        public async Task<bool> AnyAsync(Expression<Func<T, bool>>? predicate = null, CancellationToken cancellationToken = default)
        {
            return await (predicate == null ? _dbSet.AnyAsync(cancellationToken) : _dbSet.AnyAsync(predicate, cancellationToken));
        }

        public async Task<bool> AllAsync(Expression<Func<T, bool>> predicate, CancellationToken cancellationToken = default)
        {
            return await _dbSet.AllAsync(predicate, cancellationToken);
        }

        // ---------------------- CUD OPERATIONS ----------------------

        public async Task<EntityEntry<T>> AddAsync(T entity, CancellationToken cancellationToken = default)
        {
            return await _dbSet.AddAsync(entity, cancellationToken);
        }

        public IEnumerable<T> AddRange(IEnumerable<T> entities)
        {
            _dbSet.AddRange(entities);
            return entities;
        }

        public async Task<IEnumerable<T>> AddRangeAsync(IEnumerable<T> entities, CancellationToken cancellationToken = default)
        {
            await _dbSet.AddRangeAsync(entities, cancellationToken);
            return entities;
        }

        public T Update(T entity)
        {
            _dbSet.Update(entity);
            return entity;
        }

        public IEnumerable<T> UpdateRange(IEnumerable<T> entities)
        {
            _dbSet.UpdateRange(entities);
            return entities;
        }

        public void Delete(T entity)
        {
            _dbSet.Remove(entity);
        }
        public void DeleteRange(IEnumerable<T> entities)
        {
            _dbSet.RemoveRange(entities);
        }

        public void ClearTracking()
        {
            _context.ChangeTracker.Clear();
        }
    }
}
