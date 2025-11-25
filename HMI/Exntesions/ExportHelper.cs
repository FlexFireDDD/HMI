using desktop.Models.Base;
using System.Collections.Concurrent;
using System.Reflection;

namespace desktop.Exntesions;

public static class ExportHelper
{
    public static ConcurrentDictionary<Type, string> CSVHeaderCache = new();

    public static string GetCSVHeader<T>() where T : BaseEntity
    {
        if (CSVHeaderCache.TryGetValue(typeof(T), out var csvHeader) && !string.IsNullOrEmpty(csvHeader))
        {
            return csvHeader;
        }

        var exportProps = typeof(T).GetProperties()
            .Where(p => p.GetCustomAttribute<ExportIndexAttribute>() is not null)
            .Select(p => (p.Name, p.GetCustomAttribute<ExportIndexAttribute>()!.Index))
            .OrderBy(a => a.Index)
            .Select(a => a.Name)
            .ToList();
        var header = string.Join(',', exportProps);
        CSVHeaderCache[typeof(T)] = header;
        return header;
    }
}

[AttributeUsage(AttributeTargets.Property, AllowMultiple = false)]
public class ExportIndexAttribute : Attribute
{
    public ExportIndexAttribute(int index)
    {
        Index = index;
    }

    public int Index { get; }
}

[AttributeUsage(AttributeTargets.Class, AllowMultiple = false)]
public class DivisionAttribute : Attribute
{
    public DivisionAttribute(string division)
    {
        Division = division;
    }

    public string Division { get; }
}

