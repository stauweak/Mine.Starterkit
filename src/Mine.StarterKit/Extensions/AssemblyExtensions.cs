using System.Reflection;

namespace Mine.StarterKit.Extensions
{
    internal static class AssemblyExtensions
    {
        /// <summary>
        /// source: https://github.com/microsoft/testfx/issues/2609
        /// </summary>
        /// <param name="assembly"></param>
        /// <returns></returns>
        internal static Type[] GetTypesSafe(this Assembly assembly)
        {
            try
            {
                // Return types when we were able to load all of them from an assembly.
                return assembly.GetTypes();
            }
            catch (ReflectionTypeLoadException ex)
            {
                // Return the types that we were able to load.
                return ex.Types.Where(type => type is not null).ToArray()!;
            }
        }
    }
}
