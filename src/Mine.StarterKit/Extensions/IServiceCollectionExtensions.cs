using Mine.StarterKit;
using Mine.StarterKit.Extensions;
using System.Reflection;

namespace Microsoft.Extensions.DependencyInjection
{
    public static class IServiceCollectionExtensions
    {

        /// <summary>
        /// Register all types deriving from this framework types : <see cref="IService"/>, <see cref="IProvider"/>
        /// </summary>
        /// <param name="services"><see cref="IServiceCollection"/></param>
        /// <returns><see cref="IServiceCollection"/></returns>
        public static IServiceCollection AddStarterKitContracts(this IServiceCollection services)
        {
            services.RegisterTypes<IService>();
            services.RegisterTypesWithoutInterfaces<IService>();
            services.RegisterTypes<IProvider>();

            return services;
        }

        /// <summary>
        /// Register all types deriving from this framework types : <see cref="IService"/>, <see cref="IProvider"/>
        /// </summary>
        /// <param name="services"><see cref="IServiceCollection"/></param>
        /// <param name="assemblyNames">Nom des assembly à chargées spécifiquement pour enregistrement des types qui ne sont pas encore chargé par JIT
        /// à utiliser essentiellement lorsque l'on utilise pas <see cref="Mine.StarterKit.EntityFramework"/></param>
        /// <returns><see cref="IServiceCollection"/></returns>
        [Obsolete("Ne faites pas ça, je vous en prie. Avec EntityFramework ça charge tout bien comme il faut.")]
        public static IServiceCollection AddStarterKitContracts(this IServiceCollection services, AssemblyName[] assemblyNames)
        {
            if(assemblyNames is not null && assemblyNames.Length > 0)
            {
                foreach (var assemblyName in assemblyNames)
                {   
                    if(!AppDomain.CurrentDomain
                        .GetAssemblies()
                        .Any(assembly => assembly.GetName().ToString() == assemblyName.ToString()))
                    {
                        Assembly.Load(assemblyName);
                    }
                }
            }            

            services.RegisterTypes<IService>();
            services.RegisterTypesWithoutInterfaces<IService>();
            services.RegisterTypes<IProvider>();

            return services;
        }


        private static void RegisterTypesWithoutInterfaces<T>(this IServiceCollection services)
        {
            var type = typeof(T);

            var implementationClasses = AppDomain.CurrentDomain.GetAssemblies()
                .SelectMany(assembly => assembly.GetTypesSafe())
                .Where(t => t.IsAssignableTo(type) && t.IsClass)
                .ToList();

            foreach (var service in implementationClasses)
            {
                services.AddTransient(service);
            }
        }

        private static void RegisterTypes<T>(this IServiceCollection services)
        {
            var type = typeof(T);

            var interfaces = AppDomain.CurrentDomain.GetAssemblies()
                            .SelectMany(assembly => assembly.GetTypesSafe())
                            .Where(t => t.IsAssignableTo(type) && t.IsInterface && t != type)
                            .ToList();

            var implementationClasses = AppDomain.CurrentDomain.GetAssemblies()
                .SelectMany(assembly => assembly.GetTypesSafe())
                .Where(t => t.IsAssignableTo(type) && t.IsClass);

            foreach (var servicesInterface in interfaces)
            {
                var implementationType = implementationClasses
                    .SingleOrDefault(t => t.IsAssignableTo(servicesInterface));

                if (implementationType != null)
                {
                    services.AddTransient(servicesInterface, implementationType);
                }
            }
        }
    }
}
