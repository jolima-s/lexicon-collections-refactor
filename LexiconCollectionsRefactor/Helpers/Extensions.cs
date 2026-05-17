using System.ComponentModel.DataAnnotations;
using System.Reflection;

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
    }
}
