using AssetPulse.Application.Common.CQRS;
using FluentValidation;
using Microsoft.Extensions.DependencyInjection;
using AssetPulse.Application;

namespace AssetPulse.UnitTests.Application.CQRS
{
    [TestFixture]
    public class CqrsDispatcherTests
    {
        private sealed record TestCommand(string Name) : ICommand;

        private sealed record TestResultCommand(int Value)
            : ICommand<int>;

        private sealed record TestQuery(int Value)
            : IQuery<int>;

        private sealed class TestCommandHandler
            : ICommandHandler<TestCommand>
        {
            public bool Executed { get; private set; }

            public Task HandleAsync(
                TestCommand command,
                CancellationToken cancellationToken)
            {
                Executed = true;

                return Task.CompletedTask;
            }
        }

        private sealed class TestResultCommandHandler
            : ICommandHandler<TestResultCommand, int>
        {
            public Task<int> HandleAsync(
                TestResultCommand command,
                CancellationToken cancellationToken)
            {
                return Task.FromResult(command.Value * 2);
            }
        }

        private sealed class TestQueryHandler
            : IQueryHandler<TestQuery, int>
        {
            public Task<int> HandleAsync(
                TestQuery query,
                CancellationToken cancellationToken)
            {
                return Task.FromResult(query.Value);
            }
        }

        private static ServiceCollection CreateServices()
        {
            var services = new ServiceCollection();

            services.AddApplication();

            return services;
        }

        [Test]
        public async Task SendAsync_WithValidCommand_ShouldExecuteHandler()
        {
            var services = CreateServices();
            var handler = new TestCommandHandler();

            services.AddSingleton<ICommandHandler<TestCommand>>(handler);

            using var provider = services.BuildServiceProvider();
            using var scope = provider.CreateScope();

            var dispatcher = scope.ServiceProvider
                .GetRequiredService<ICqrsDispatcher>();

            await dispatcher.SendAsync(new TestCommand("Valid"));

            Assert.That(handler.Executed, Is.True);
        }

        [Test]
        public async Task SendAsync_WithResult_ShouldReturnHandlerResult()
        {
            var services = CreateServices();

            services.AddSingleton<
                ICommandHandler<TestResultCommand, int>>(
                    new TestResultCommandHandler());

            using var provider = services.BuildServiceProvider();
            using var scope = provider.CreateScope();

            var dispatcher = scope.ServiceProvider
                .GetRequiredService<ICqrsDispatcher>();

            var result = await dispatcher.SendAsync(
                new TestResultCommand(10));

            Assert.That(result, Is.EqualTo(20));
        }

        [Test]
        public async Task QueryAsync_ShouldReturnHandlerResult()
        {
            var services = CreateServices();

            services.AddSingleton<IQueryHandler<TestQuery, int>>(
                new TestQueryHandler());

            using var provider = services.BuildServiceProvider();
            using var scope = provider.CreateScope();

            var dispatcher = scope.ServiceProvider
                .GetRequiredService<ICqrsDispatcher>();

            var result = await dispatcher.QueryAsync(new TestQuery(42));

            Assert.That(result, Is.EqualTo(42));
        }

        [Test]
        public void SendAsync_WithInvalidCommand_ShouldNotExecuteHandler()
        {
            var services = CreateServices();
            var handler = new TestCommandHandler();

            var validator = new InlineValidator<TestCommand>();

            validator.RuleFor(x => x.Name).NotEmpty();

            services.AddSingleton<IValidator<TestCommand>>(validator);
            services.AddSingleton<ICommandHandler<TestCommand>>(handler);

            using var provider = services.BuildServiceProvider();
            using var scope = provider.CreateScope();

            var dispatcher = scope.ServiceProvider
                .GetRequiredService<ICqrsDispatcher>();

            Assert.ThrowsAsync<ValidationException>(
                async () => await dispatcher.SendAsync(
                    new TestCommand(string.Empty)));

            Assert.That(handler.Executed, Is.False);
        }

        [Test]
        public void SendAsync_WithoutHandler_ShouldThrowException()
        {
            var services = CreateServices();

            using var provider = services.BuildServiceProvider();
            using var scope = provider.CreateScope();

            var dispatcher = scope.ServiceProvider
                .GetRequiredService<ICqrsDispatcher>();

            Assert.ThrowsAsync<InvalidOperationException>(
                async () => await dispatcher.SendAsync(
                    new TestCommand("Valid")));
        }

        [Test]
        public void SendAsync_WithMultipleHandlers_ShouldThrowException()
        {
            var services = CreateServices();

            services.AddSingleton<ICommandHandler<TestCommand>>(
                new TestCommandHandler());

            services.AddSingleton<ICommandHandler<TestCommand>>(
                new TestCommandHandler());

            using var provider = services.BuildServiceProvider();
            using var scope = provider.CreateScope();

            var dispatcher = scope.ServiceProvider
                .GetRequiredService<ICqrsDispatcher>();

            Assert.ThrowsAsync<InvalidOperationException>(
                async () => await dispatcher.SendAsync(
                    new TestCommand("Valid")));
        }
    }
}
