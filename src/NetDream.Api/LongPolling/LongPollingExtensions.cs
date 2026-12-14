using Microsoft.Extensions.DependencyInjection;
using System.Reflection;

namespace NetDream.Api.LongPolling
{
    public static class LongPollingExtensions
    {

        public static IServiceCollection AddLongPolling(this IServiceCollection services)
        {
            services.AddTransient<ConnectionHub>();

            foreach (var type in Assembly.GetEntryAssembly().ExportedTypes)
            {
                if (type.GetTypeInfo().BaseType == typeof(ConnectionHandler))
                {
                    services.AddSingleton(type);
                }
            }

            return services;
        }
    }
}
