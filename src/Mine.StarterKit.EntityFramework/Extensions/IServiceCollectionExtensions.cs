using Mine.StarterKit.EntityFramework;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace Mine.StarterKit.EntityFramework.Extensions
{
    public static class IServiceCollectionExtensions
    {
        /// <summary>
        /// Ajoute toutes les dépendances liées à l'utilisation d'EntityFramework 
        /// Génération des classes d'accès aux données <see cref="DataRepository{TEntity, TDbContext}"/> et <see cref="IDataWriter{TEntity}"/>, <see cref="IDataReader{TEntity}"/> et <see cref="IDataDeleter{TEntity}"/>
        /// Ajout du DbContext pour une base de données Azure SQL, les migrations doivent se trouver dans la même assembly que le DbContext
        /// </summary>
        /// <typeparam name="TDbContext"></typeparam>
        /// <param name="services"><see cref="IServiceCollection"/></param>
        /// <param name="connectionString">chaine de connexion au serveur SQL</param>
        /// <returns><see cref="IServiceCollection"/></returns>
        public static IServiceCollection AddEntityFramework<TDbContext>(this IServiceCollection services, Action<DbContextOptionsBuilder>? optionsAction = null) where TDbContext : DbContext
        {
            var assemblies = AppDomain.CurrentDomain.GetAssemblies();

            var dataReadersInterfaceType = typeof(IDataReader<>);
            var dataWritersInterfaceType = typeof(IDataWriter<>);
            var dataDeletersInterfaceType = typeof(IDataDeleter<>);

            services.AddDbContext<TDbContext>(optionsAction);

            var entitiesTypes = assemblies
                .SelectMany(assembly => assembly.GetTypes())
                .Where(type => type.IsAssignableTo(typeof(BaseEntity)) && type != typeof(BaseEntity))
                .ToList();

            var dataRepositoryType = typeof(DataRepository<,>);

            foreach (var entityType in entitiesTypes)
            {
                var implementationClass = assemblies
                    .SelectMany(assembly => assembly.GetTypes())
                    .SingleOrDefault(t => t.IsAssignableTo(dataReadersInterfaceType.MakeGenericType(entityType)) && t.IsClass && !t.IsAbstract);

                if (implementationClass != null)
                {
                    services.AddTransient(dataReadersInterfaceType.MakeGenericType(entityType), implementationClass);
                    services.AddTransient(dataWritersInterfaceType.MakeGenericType(entityType), implementationClass);
                    services.AddTransient(dataDeletersInterfaceType.MakeGenericType(entityType), implementationClass);
                }
                else
                {
                    var dataRepositoryForType = dataRepositoryType.MakeGenericType(entityType, typeof(TDbContext));

                    services.AddTransient(dataReadersInterfaceType.MakeGenericType(entityType), dataRepositoryForType);
                    services.AddTransient(dataWritersInterfaceType.MakeGenericType(entityType), dataRepositoryForType);
                    services.AddTransient(dataDeletersInterfaceType.MakeGenericType(entityType), dataRepositoryForType);
                }
            }

            return services;
        }

        /// <summary>
        /// Application des migration à la base de données
        /// </summary>
        /// <typeparam name="TDbContext">DbContext type</typeparam>
        /// <param name="services"><see cref="IServiceProvider"/></param>
        /// <returns><see cref="IServiceProvider"/></returns>
        public static async Task<IServiceProvider> SetupDatabaseAsync<TDbContext>(this IServiceProvider services, bool migrate = true, CancellationToken cancellationToken = default) where TDbContext : DbContext
        {
            using var serviceScope = services.CreateScope();
            var context = serviceScope.ServiceProvider.GetService<TDbContext>();
            if (context is null)
            {
                throw new NullReferenceException(nameof(context));
            }
            if (migrate)
            {
                await context.Database.MigrateAsync(cancellationToken);
            }
            else
            {
                var ensureCreatedSucceeded = await context.Database.EnsureCreatedAsync(cancellationToken);
                if (!ensureCreatedSucceeded)
                {
                    throw new Exception("Database has not been created.");
                }
            }

            return services;
        }

        /// <summary>
        /// Application des migration à la base de données
        /// </summary>
        /// <typeparam name="TDbContext">DbContext type</typeparam>
        /// <param name="services"><see cref="IServiceProvider"/></param>
        /// <returns><see cref="IServiceProvider"/></returns>
        public static IServiceProvider SetupDatabase<TDbContext>(this IServiceProvider services, bool migrate = true) where TDbContext : DbContext
        {
            using var serviceScope = services.CreateScope();
            var context = serviceScope.ServiceProvider.GetService<TDbContext>();
            if (migrate)
            {
                context?.Database.Migrate();
            }
            else
            {
                context?.Database.EnsureCreated();
            }

            return services;
        }
    }
}
