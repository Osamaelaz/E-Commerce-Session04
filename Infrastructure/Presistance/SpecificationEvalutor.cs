namespace Presistance
{
    internal static class SpecificationEvalutor
    {
        public static IQueryable<TEntity> CreateQuery<TEntity, TKey>(IQueryable<TEntity> inputQuery,
            ISpecification<TEntity, TKey> specification) where TEntity : BaseEntity<TKey>
        {
            var query = inputQuery;
            if (specification.Criteria is not null) query = query.Where(specification.Criteria);

            if (specification.OrderBy is not null) query = query.OrderBy(specification.OrderBy);

            if (specification.OrderByDescending is not null)
                query = query.OrderByDescending(specification.OrderByDescending);

            if (specification.IncludeExpressions is not null && specification.IncludeExpressions.Count > 0)
                query = specification.IncludeExpressions.Aggregate(query,
                    (curentQuery, expression) => curentQuery.Include(expression));

            if (specification.IsPaginated)
                query = query.Skip(specification.Skip).Take(specification.Take);

            return query;
        }
    }
}
