using System.Reflection;
using Xunit;

namespace AngeloDotNet.Blazor.Ui.Tests;

/// <summary>
/// Verifica che le API pubbliche della libreria non espongano tipi di MudBlazor.
/// </summary>
public sealed class AbstractionGuardTests
{
    private const BindingFlags AllDeclared = BindingFlags.Instance | BindingFlags.Static
        | BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.DeclaredOnly;

    [Fact]
    public void Public_api_does_not_expose_mudblazor_types()
    {
        Type[] types = typeof(UiOptions).Assembly.GetExportedTypes();

        List<string> violations = [.. types.SelectMany(FindViolations).Distinct()];

        Assert.NotEmpty(types);
        Assert.Empty(violations);
    }

    [Theory]
    [InlineData(typeof(ExposesProperty))]
    [InlineData(typeof(ExposesGenericParameter))]
    [InlineData(typeof(ExposesBaseType))]
    [InlineData(typeof(ExposesProtectedField))]
    public void Guard_detects_exposed_types(Type offender) => Assert.NotEmpty(FindViolations(offender));

    private static IEnumerable<string> FindViolations(Type type) =>
        from exposed in ExposedTypes(type)
        from part in Flatten(exposed.Type)
        where part.Namespace?.Split('.')[0] == "MudBlazor"
        select $"{type.FullName}.{exposed.Member}: {part.Name}";

    private static IEnumerable<(string Member, Type Type)> ExposedTypes(Type type)
    {
        if (type.BaseType is not null)
        {
            yield return ("base", type.BaseType);
        }

        foreach (Type contract in type.GetInterfaces())
        {
            yield return ("interfaccia", contract);
        }

        foreach (Type argument in type.GetGenericArguments().SelectMany(a => a.IsGenericParameter
            ? a.GetGenericParameterConstraints()
            : []))
        {
            yield return ("vincolo generico", argument);
        }

        // Metodi e costruttori includono gli accessor di proprietà ed eventi
        foreach (MethodBase method in type.GetMethods(AllDeclared).Cast<MethodBase>()
            .Concat(type.GetConstructors(AllDeclared))
            .Where(m => m.IsPublic || m.IsFamily || m.IsFamilyOrAssembly))
        {
            if (method is MethodInfo info)
            {
                yield return (method.Name, info.ReturnType);
            }

            foreach (ParameterInfo parameter in method.GetParameters())
            {
                yield return (method.Name, parameter.ParameterType);
            }
        }

        foreach (FieldInfo field in type.GetFields(AllDeclared)
            .Where(f => f.IsPublic || f.IsFamily || f.IsFamilyOrAssembly))
        {
            yield return (field.Name, field.FieldType);
        }
    }

    private static IEnumerable<Type> Flatten(Type type)
    {
        if (type.HasElementType)
        {
            return Flatten(type.GetElementType()!);
        }

        return type.IsGenericType
            ? type.GetGenericArguments().SelectMany(Flatten).Prepend(type)
            : [type];
    }

    // Tipi di esempio che violano la regola: dimostrano che il controllo non passa a vuoto
    private sealed class ExposesProperty
    {
        public MudBlazor.Color Color { get; set; }
    }

    private sealed class ExposesGenericParameter
    {
        public static void Use(List<MudBlazor.Variant[]> variants) => variants.Clear();
    }

    private sealed class ExposesBaseType : MudBlazor.MudTheme;

    private abstract class ExposesProtectedField
    {
        protected MudBlazor.Size Size = MudBlazor.Size.Small;

        public int Read() => (int)Size;
    }
}
