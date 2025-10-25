using desktop.Exntesions;
using desktop.Models.Base;
using SqlSugar;

namespace desktop.Models;

[SugarTable("AppVersion")]
[DatabaseConfigId("Test")]
public class AppVersion : BaseEntity
{
    public string Version { get; set; } = string.Empty;
    public DateTime ReleaseDate { get; set; }
    public DateTime UpdateTime { get; set; }
}

public class ServerVersionDto
{
    public string Version { get; set; }
    public DateTime ReleaseDate { get; set; }
}