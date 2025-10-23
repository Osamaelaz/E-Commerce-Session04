using System.Linq.Expressions;

namespace Domain.Contracts
{
    public interface ISpecification<TEntity, TKey> where TEntity : BaseEntity<TKey>
    {
        //Signature For Property [Expression ==> Where]
        public Expression<Func<TEntity, bool>>? Criteria { get; }
        //Signature For Property [Expression ==> Include]
        public List<Expression<Func<TEntity, object>>> IncludeExpressions { get; }
        //OrderBy , OrderByDescending [Expression]
        public Expression<Func<TEntity, object>> OrderBy { get; }
        public Expression<Func<TEntity, object>> OrderByDescending { get; }
        //Pagination [Skip - Take] [ints]
        public int Take { get; }    
        public int Skip { get; }
        public bool IsPaginated { get; }
    }
}
