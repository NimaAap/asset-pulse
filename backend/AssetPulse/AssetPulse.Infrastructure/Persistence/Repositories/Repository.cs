using AssetPulse.Application.Common.Interfaces.Persistence;
using AssetPulse.Domain.Common;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Text;

namespace AssetPulse.Infrastructure.Persistence.Repositories
{
    public abstract class Repository<T> : IRepository<T>
       where T : AggregateRoot
    {
        protected readonly AssetPulseDbContext Context;
        protected readonly DbSet<T> DbSet;

        protected Repository(AssetPulseDbContext context)
        {
            Context = context;
            DbSet = context.Set<T>();
        }

        public async Task<T?> GetByIdAsync(
            Guid id,
            IReadOnlyCollection<Expression<Func<T, object?>>>? includes = null,
            CancellationToken cancellationToken = default)
        {
            var query = ApplyIncludes(DbSet, includes);

            return await query.SingleOrDefaultAsync(
                entity => entity.Id == id,
                cancellationToken);
        }

        public async Task<IReadOnlyList<T>> GetAsync(
            Expression<Func<T, bool>>? filter = null,
            IReadOnlyCollection<Expression<Func<T, object?>>>? includes = null,
            Expression<Func<T, object?>>? orderBy = null,
            bool descending = false,
            int skip = 0,
            int take = 100,
            CancellationToken cancellationToken = default)
        {
            ArgumentOutOfRangeException.ThrowIfNegative(skip);
            ArgumentOutOfRangeException.ThrowIfNegativeOrZero(take);

            IQueryable<T> query = DbSet;

            if (filter is not null)
            {
                query = query.Where(filter);
            }

            query = ApplyIncludes(query, includes);

            var orderedQuery = orderBy is null
                ? descending
                    ? query.OrderByDescending(x => x.Id)
                    : query.OrderBy(x => x.Id)
                : ApplyOrdering(query, orderBy, descending)
                    .ThenBy(x => x.Id);

            return await orderedQuery
                .Skip(skip)
                .Take(take)
                .ToListAsync(cancellationToken);
        }

        public Task<bool> ExistsAsync(
            Expression<Func<T, bool>> filter,
            CancellationToken cancellationToken = default)
        {
            return DbSet.AnyAsync(filter, cancellationToken);
        }

        public Task<int> CountAsync(
            Expression<Func<T, bool>>? filter = null,
            CancellationToken cancellationToken = default)
        {
            return filter is null
                ? DbSet.CountAsync(cancellationToken)
                : DbSet.CountAsync(filter, cancellationToken);
        }

        public void Add(T entity)
        {
            DbSet.Add(entity);
        }

        public void Remove(T entity)
        {
            DbSet.Remove(entity);
        }

        private static IQueryable<T> ApplyIncludes(
            IQueryable<T> query,
            IReadOnlyCollection<Expression<Func<T, object?>>>? includes)
        {
            if (includes is null)
                return query;

            foreach (var include in includes)
            {
                query = query.Include(include);
            }

            return query;
        }

        private static IOrderedQueryable<T> ApplyOrdering(
            IQueryable<T> query,
            Expression<Func<T, object?>> orderBy,
            bool descending)
        {
            Expression body = orderBy.Body;

            if (body is UnaryExpression conversion
                && conversion.NodeType == ExpressionType.Convert
                && conversion.Type == typeof(object))
            {
                body = conversion.Operand;
            }

            var keySelector = Expression.Lambda(
                body, orderBy.Parameters);

            var method = descending
                ? nameof(Queryable.OrderByDescending)
                : nameof(Queryable.OrderBy);

            var expression = Expression.Call(
                typeof(Queryable),
                method,
                new[] { typeof(T), body.Type },
                query.Expression,
                Expression.Quote(keySelector));

            return (IOrderedQueryable<T>)
                query.Provider.CreateQuery<T>(expression);
        }

        public Task<T?> GetByIdAsync(
            Guid id,
            CancellationToken cancellationToken = default)
        {
            return GetByIdAsync(
                id,
                includes: null,
                cancellationToken: cancellationToken);
        }

        public Task<bool> ExistsAsync(
            Guid id,
            CancellationToken cancellationToken = default)
        {
            return DbSet.AnyAsync(
                entity => entity.Id == id,
                cancellationToken);
        }
    }
}
