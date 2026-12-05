using System.Reflection;

namespace Common.Assemblies;

public static class AssemblyScanner
{
    public static IEnumerable<Type> GetImplementations(
        Assembly assembly,
        Type interfaceType )
    {
        return assembly
            .GetTypes()
            .Where( type =>
                type is { IsClass: true, IsAbstract: false }
                && interfaceType.IsAssignableFrom( type ) );
    }
}
