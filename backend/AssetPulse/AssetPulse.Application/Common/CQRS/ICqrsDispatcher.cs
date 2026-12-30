namespace AssetPulse.Application.Common.CQRS
{
    public interface ICqrsDispatcher
    {
        Task SendAsync(
            ICommand command,
            CancellationToken cancellationToken = default);

        Task<TResult> SendAsync<TResult>(
            ICommand<TResult> command,
            CancellationToken cancellationToken = default);

        Task<TResult> QueryAsync<TResult>(
            IQuery<TResult> query,
            CancellationToken cancellationToken = default);
    }
}
