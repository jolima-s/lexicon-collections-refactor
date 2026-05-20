using System.ComponentModel.DataAnnotations;
using System.Reflection;
using System.Globalization;

namespace LexiconCollectionsRefactor.Helpers
{
    public static class Extensions
    {
        public static string GetDisplayName(this Enum enumValue) =>
            enumValue.GetType()
                .GetMember(enumValue.ToString())
                .First()
                .GetCustomAttribute<DisplayAttribute>()
                ?.GetName()
            ?? enumValue.ToString();

        public static string GetDisplayName(this PropertyInfo property) =>
            property.GetCustomAttribute<DisplayAttribute>()?.GetName()
            ?? property.Name;

        public static string GetDisplayName(this Type type) =>
            type.GetCustomAttribute<DisplayAttribute>()?.GetName()
            ?? type.Name;

        public static string ToTitleCase(this string str) =>
            CultureInfo.CurrentCulture.TextInfo.ToTitleCase(str.ToLower());

        public static List<(string label, Type value)> GetDerivedTypes<T>() where T : class =>
            AppDomain.CurrentDomain.GetAssemblies()
                .SelectMany(domainAssembly => domainAssembly.GetTypes())
                .Where(type => type.IsSubclassOf(typeof(T)))
                .Select(type => (label: type.GetDisplayName(), value: type))
                .ToList();

        public static List<(string label, PropertyInfo value)> GetClassProperties<T>() where T : class =>
            typeof(T).GetProperties()
                .Select(property => (label: property.GetDisplayName(), value: property))
                .ToList();
    }
}
