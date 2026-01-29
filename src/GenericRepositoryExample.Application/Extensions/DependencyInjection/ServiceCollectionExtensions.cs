namespace GenericRepositoryExample.Application.Extensions.DependencyInjection
{
    using GenericRepositoryExample.Application.Authors;
    using Microsoft.Extensions.DependencyInjection;

    public static class ServiceCollectionExtensions
    {
        public static IServiceCollection AddApplication(this IServiceCollection services)
        {
            services.AddScoped<AuthorsService>();
            return services;
        }
    }
}
