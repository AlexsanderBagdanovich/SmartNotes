using Microsoft.Extensions.DependencyInjection;
using SmartNotes.Domain.Interfaces;
using SmartNotes.Infrastructure.Data;

namespace SmartNotes.Infrastructure.Extensions
{
    // Расширение для регистрации инфраструктуры
    public static class InfrastructureExtensions
    {
        public static IServiceCollection AddInfrastructure(this IServiceCollection services)
        {
            services.AddSingleton<INotesRepository, InMemoryNotesRepository>();
            return services;
        }
    }
}
