using Domain.Entities;
using Presistance.Data;

namespace Presistance.Repositories
{
    internal class GenericRepository<TEntity, TKey>(storeDbContext _dbContext)
        : IGenericRepository<TEntity, TKey> where TEntity : BaseEntity<TKey>
    {
        public async Task<IEnumerable<TEntity>> GetAllAsync(bool asNoTracking = false)
            => asNoTracking ? await _dbContext.Set<TEntity>().AsNoTracking().ToListAsync()
            : await _dbContext.Set<TEntity>().ToListAsync();

        public async Task<TEntity?> GetByIdAsync(TKey key)
            => await _dbContext.Set<TEntity>().FindAsync(key);
        public async Task AddAsync(TEntity entity) => await _dbContext.Set<TEntity>().AddAsync(entity);
        public void Update(TEntity entity) => _dbContext.Set<TEntity>().Update(entity);
        public void Remove(TEntity entity) => _dbContext.Set<TEntity>().Remove(entity);
        #region Specification
        public async Task<IEnumerable<TEntity>> GetAllAsync(ISpecification<TEntity, TKey> specification)
               => await SpecificationEvalutor.CreateQuery(_dbContext.Set<TEntity>(),
                   specification).ToListAsync();
        public async Task<TEntity?> GetByIdAsync(ISpecification<TEntity, TKey> specification)
              => await SpecificationEvalutor.CreateQuery(_dbContext.Set<TEntity>(),
                  specification).FirstOrDefaultAsync();
        public async Task<int> CountAsync(ISpecification<TEntity, TKey> specification)
            => await SpecificationEvalutor.CreateQuery(_dbContext.Set<TEntity>(),
                specification).CountAsync();
        #endregion

    }
}
