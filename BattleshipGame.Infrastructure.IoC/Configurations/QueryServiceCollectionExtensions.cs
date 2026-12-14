using System.Diagnostics.CodeAnalysis;
using BattleshipGame.Application.Queries.SearchVessels;
using BattleshipGame.Infrastructure.PipelineBehaviors;
using FluentValidation;
using Buseon.Infrastructure.Abstractions;
using Buseon.Infrastructure.Mediator.Registration;
using Microsoft.Extensions.DependencyInjection;

namespace BattleshipGame.Infrastructure.IoC.Configurations;

[ExcludeFromCodeCoverage]
public static class QueryServiceCollectionExtensions
{
    private const string SubNamespace = "BattleshipGame.Application.Queries";

    public static void AddQueryValidators(this IServiceCollection services)
    {
        services.AddValidatorsFromAssemblyContaining<SearchVesselsQuery>(filter: f => f.ValidatorType.Namespace.StartsWith(SubNamespace));
        services.AddTransient(typeof(IMyPipelineBehavior<,>), typeof(RequestValidationBehavior<,>));
    }

    public static void AddQueryHandlers(this IServiceCollection services)
    {
        services.UseMyMediator();
    }
}
