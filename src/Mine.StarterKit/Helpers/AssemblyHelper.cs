using System.Reflection;

namespace Mine.StarterKit.Helpers
{
    public static class AssemblyHelper
    {
        /// <summary>
        /// Retour un tableau de <see cref="AssemblyName"/> qui correspondent au noms passé en paramètre 
        /// Dans l'assembly d'entrée qui correspond à l'application qui intègre le package
        /// </summary>
        /// <param name="assemblyNames">Nom des assembly à chercher dans les assemblies reférencées par le point d'entré de l'application</param>
        /// <returns><see cref="AssemblyName[]"/></returns>
        public static AssemblyName[] FindAssemblyNames(string[] assemblyNames)
        {
            return Assembly.GetEntryAssembly()?
                .GetReferencedAssemblies()
                .Where(assemblyName => assemblyNames.Contains(assemblyName.Name))
                .ToArray()
                ?? [];
        }
    }
}
