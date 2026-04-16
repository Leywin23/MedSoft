using MedSoftware.Strategies;

namespace MedSoftware.Extension
{
    public static class ServiceCollectionExtension
    {
        public static IServiceCollection AddPaymentStrategiesByReflection(this IServiceCollection services)
        {
            var baseType = typeof(PaymentStrategy);
            var assembly = baseType.Assembly;

            var strategyTypes = assembly.GetTypes()
                .Where(t=>t.IsClass && !t.IsAbstract && baseType.IsAssignableFrom(t));

            foreach(var strategyType in strategyTypes)
            {
                services.AddScoped(strategyType);
                services.AddScoped(baseType, strategyType);
            }

            return services;
        }
    }
}
