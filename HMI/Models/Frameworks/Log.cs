using desktop.Exntesions;
using desktop.Models.Base;
using Microsoft.Identity.Client;
using SqlSugar;

namespace desktop.Models.Frameworks;

[SugarTable("Log")]
[DatabaseConfigId("Sys")]
public class Log : BaseEntity
{
    public Log()
    {
        OccurredTime = DateTime.Now;
    }

    public static Log Create(string message, string location, LogLevel level = LogLevel.Info)
    {
        var log = new Log
        {
            Message = message,
            Location = location,
            Level = level
        };
        return log;
    }

    [ExportIndex(1)]
    public string Message { get; set; } = string.Empty;
    [ExportIndex(2)]
    public string Location { get; set; } = string.Empty;
    [ExportIndex(3)]
    public LogLevel Level { get; set; } = LogLevel.Info;
    [ExportIndex(4)]
    public DateTime OccurredTime { get; set; }
}