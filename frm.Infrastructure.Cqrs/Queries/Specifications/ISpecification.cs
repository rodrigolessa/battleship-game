using System.Linq.Expressions;
using Buseon.Infrastructure.Abstractions;

namespace frm.Infrastructure.Cqrs.Queries.Specifications;

public interface ISpecification<T> : IQuery<IEnumerable<T>> where T : class
{
    Expression<Func<T, bool>> SatisfiedBy();
}
