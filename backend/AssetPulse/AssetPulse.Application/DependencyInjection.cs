using AssetPulse.Application.Common.CQRS;
using AssetPulse.Application.Common.Interfaces.Events;
using FluentValidation;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace AssetPulse.Application
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddApplication(
            this IServiceCollection services)
        {
            var assembly = typeof(DependencyInjection).Assembly;

            services.TryAddScoped<ICqrsDispatcher, CqrsDispatcher>();

            services.AddValidatorsFromAssembly(
                assembly,
                ServiceLifetime.Scoped);

            var handlerDefinitions = new HashSet<Type>
        {
            typeof(ICommandHandler<>),
            typeof(ICommandHandler<,>),
            typeof(IQueryHandler<,>),
            typeof(IDomainEventHandler<>)
        };

            var implementations = assembly.GetTypes()
                .Where(type =>
                    type.IsClass &&
                    !type.IsAbstract &&
                    !type.ContainsGenericParameters);

            foreach (var implementation in implementations)
            {
                var contracts = implementation.GetInterfaces()
                    .Where(contract =>
                        contract.IsGenericType &&
                        handlerDefinitions.Contains(
                            contract.GetGenericTypeDefinition()));

                foreach (var contract in contracts)
                {
                    services.TryAddEnumerable(
                        ServiceDescriptor.Scoped(
                            contract,
                            implementation));
                }
            }

            return services;
        }
    }
}
