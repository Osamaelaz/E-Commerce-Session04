namespace Domain.Contracts
{
    public interface IUnitOfWork
    {
        Task<int> SaveChangesAsync();
        //Method return obj from IGenericRepository
        //new GenericRepository<Product,int>
        //new GenericRepository<User,string>
        IGenericRepository<TEntity, TKey> GetRepository<TEntity, TKey>() 
            where TEntity : BaseEntity<TKey>;
    }
}
