using FluentValidation;
using FluentValidation.Results;
using Microsoft.Extensions.DependencyInjection;
using System.Reflection;
using ValidationException = FluentValidation.ValidationException;

namespace AssetPulse.Application.Common.CQRS
{
    public sealed class CqrsDispatcher : ICqrsDispatcher
    {
        private readonly IServiceProvider _serviceProvider;

        public CqrsDispatcher(IServiceProvider serviceProvider)
        {
            _serviceProvider = serviceProvider;
        }

        public Task SendAsync(
            ICommand command,
            CancellationToken cancellationToken = default)
        {
            ArgumentNullException.ThrowIfNull(command);

            return (Task)Invoke(
                nameof(ExecuteCommandAsync),
                new[] { command.GetType() },
                command,
                cancellationToken);
        }

        public Task<TResult> SendAsync<TResult>(
            ICommand<TResult> command,
            CancellationToken cancellationToken = default)
        {
            ArgumentNullException.ThrowIfNull(command);

            return (Task<TResult>)Invoke(
                nameof(ExecuteCommandWithResultAsync),
                new[] { command.GetType(), typeof(TResult) },
                command,
                cancellationToken);
        }

        public Task<TResult> QueryAsync<TResult>(
            IQuery<TResult> query,
            CancellationToken cancellationToken = default)
        {
            ArgumentNullException.ThrowIfNull(query);

            return (Task<TResult>)Invoke(
                nameof(ExecuteQueryAsync),
                new[] { query.GetType(), typeof(TResult) },
                query,
                cancellationToken);
        }

        private async Task ExecuteCommandAsync<TCommand>(
            TCommand command,
            CancellationToken cancellationToken)
            where TCommand : ICommand
        {
            await ValidateAsync(command, cancellationToken);

            var handler = GetHandler<ICommandHandler<TCommand>>();

            await handler.HandleAsync(command, cancellationToken);
        }

        private async Task<TResult>
            ExecuteCommandWithResultAsync<TCommand, TResult>(
                TCommand command,
                CancellationToken cancellationToken)
            where TCommand : ICommand<TResult>
        {
            await ValidateAsync(command, cancellationToken);

            var handler =
                GetHandler<ICommandHandler<TCommand, TResult>>();

            return await handler.HandleAsync(
                command, cancellationToken);
        }

        private async Task<TResult> ExecuteQueryAsync<TQuery, TResult>(
            TQuery query,
            CancellationToken cancellationToken)
            where TQuery : IQuery<TResult>
        {
            await ValidateAsync(query, cancellationToken);

            var handler =
                GetHandler<IQueryHandler<TQuery, TResult>>();

            return await handler.HandleAsync(
                query, cancellationToken);
        }

        private async Task ValidateAsync<TRequest>(
            TRequest request,
            CancellationToken cancellationToken)
        {
            var validators =
                _serviceProvider.GetServices<IValidator<TRequest>>();

            var failures = new List<ValidationFailure>();

            foreach (var validator in validators)
            {
                var result = await validator.ValidateAsync(
                    request, cancellationToken);

                failures.AddRange(result.Errors);
            }

            if (failures.Count > 0)
            {
                throw new ValidationException(failures);
            }
        }

        private THandler GetHandler<THandler>()
            where THandler : class
        {
            var handlers = _serviceProvider
                .GetServices<THandler>()
                .ToArray();

            if (handlers.Length != 1)
            {
                throw new InvalidOperationException(
                    $"Expected exactly one handler for " +
                    $"{typeof(THandler).Name}, " +
                    $"but found {handlers.Length}.");
            }

            return handlers[0];
        }

        private object Invoke(
            string methodName,
            Type[] genericArguments,
            object request,
            CancellationToken cancellationToken)
        {
            var method = typeof(CqrsDispatcher)
                .GetMethod(
                    methodName,
                    BindingFlags.Instance | BindingFlags.NonPublic)!
                .MakeGenericMethod(genericArguments);

            return method.Invoke(
                this,
                new object[] { request, cancellationToken })!;
        }
    }
}
