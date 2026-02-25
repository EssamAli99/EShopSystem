using EShop.Domain.Specifications;
using System.Linq.Expressions;

namespace EShop.Application.Interfaces;

public abstract class BaseSpecification<T> : ISpecification<T>
{
    protected BaseSpecification(Expression<Func<T, bool>> criteria) => Criteria = criteria;
    public Expression<Func<T, bool>> Criteria { get; private set; }
    public List<Expression<Func<T, object>>> Includes { get; } = new List<Expression<Func<T, object>>>();
    public List<Expression<Func<T, object>>> OrderBy { get; } = new List<Expression<Func<T, object>>>();
    public List<Expression<Func<T, object>>> OrderByDescending { get; } = new List<Expression<Func<T, object>>>();
    public int Take { get; private set; }
    public int Skip { get; private set; }
    public bool IsPagingEnabled { get; private set; }

    protected void AddInclude(Expression<Func<T, object>> includeExpression) => Includes.Add(includeExpression);
    protected void AddOrderBy(Expression<Func<T, object>> orderByExpression) => OrderBy.Add(orderByExpression);
    protected void AddOrderByDescending(Expression<Func<T, object>> orderByDescendingExpression) => OrderByDescending.Add(orderByDescendingExpression);

    protected void ApplyPaging(int skip, int take)
    {
        Skip = skip;
        Take = take;
        IsPagingEnabled = true;
    }
}
