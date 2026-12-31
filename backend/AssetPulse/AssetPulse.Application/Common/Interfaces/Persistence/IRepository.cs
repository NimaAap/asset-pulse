using AssetPulse.Domain.Common;
using System.Linq.Expressions;

namespace AssetPulse.Application.Common.Interfaces.Persistence
{
    public interface IRepository<T> where T : AggregateRoot
    {
        Task<T?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);

        Task<T?> GetByIdAsync(
            Guid id,
            IReadOnlyCollection<Expression<Func<T, object?>>>? includes,
            CancellationToken cancellationToken = default);

        Task<IReadOnlyList<T>> GetAsync(
            Expression<Func<T, bool>>? filter = null,
            IReadOnlyCollection<Expression<Func<T, object?>>>? includes = null,
            Expression<Func<T, object?>>? orderBy = null,
            bool descending = false,
            int skip = 0,
            int take = 100,
            CancellationToken cancellationToken = default);

        Task<bool> ExistsAsync(
            Expression<Func<T, bool>> filter,
            CancellationToken cancellationToken = default);

        Task<int> CountAsync(
            Expression<Func<T, bool>>? filter = null,
            CancellationToken cancellationToken = default);

        Task<bool> ExistsAsync(
            Guid id,
            CancellationToken cancellationToken = default);

        void Add(T entity);

        void Remove(T entity);
    }
}
