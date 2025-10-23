namespace Domain.Contracts
{
    public interface IGenericRepository<TEntity, TKey> where TEntity : BaseEntity<TKey>
    {
        //GetAll
        Task<IEnumerable<TEntity>> GetAllAsync(bool asNoTracking = false);
        //GetById
        Task<TEntity?> GetByIdAsync(TKey key);
        //Add
        Task AddAsync(TEntity entity);
        //Update
        void Update(TEntity entity);
        //Remove
        void Remove(TEntity entity);
        #region Specifications
        //GetAll
        Task<IEnumerable<TEntity>> GetAllAsync(ISpecification<TEntity,TKey> specification);
        //GetById
        Task<TEntity?> GetByIdAsync(ISpecification<TEntity, TKey> specification);
        //Count
        Task<int> CountAsync(ISpecification<TEntity, TKey> specification);  
        #endregion
    }
}
