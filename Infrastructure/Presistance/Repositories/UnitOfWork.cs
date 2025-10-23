using Presistance.Data;
using System.Collections.Concurrent;

namespace Presistance.Repositories
{
    // I Controll The Generic Not CLR
    // CLR Controll in UnitOfWork 
    public class UnitOfWork(storeDbContext dbContext) : IUnitOfWork
    {
        private ConcurrentDictionary<string, object> _repositories = new();
        public async Task<int> SaveChangesAsync() => await dbContext.SaveChangesAsync();

        public IGenericRepository<TEntity, TKey> GetRepository<TEntity, TKey>() where TEntity : BaseEntity<TKey>
        => (IGenericRepository<TEntity, TKey>)
            _repositories.GetOrAdd(typeof(TEntity).Name, (_) =>
            new GenericRepository<TEntity, TKey>(dbContext));
        //{
        //return new GenericRepository<TEntity, TKey>(_dbContext); ==> Create Multiable Objects 
       
        //Dictionary ==>Collection of Key/Value Pairs
        //Key: NameOfEntity [Product] ==> string
        //Value: new GenericRepository<Product,int> ==> object of GenericRepository
        //Product: new GenericRepository<Product,int>
        //Dictionary<string,object> 
        //var key = typeof(TEntity).Name;
        //if (!_repositories.ContainsKey(key))
        //    _repositories[key] = new GenericRepository<TEntity, TKey>(_dbContext);//Object
        //return (IGenericRepository<TEntity, TKey>)_repositories[key];
        //}

    }
}
