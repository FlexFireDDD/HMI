using HMI.Exntesions;
using HMI.Models.Base;
using SqlSugar;

namespace HMI.Models.Frameworks;

[SugarTable("AppVersion")]
[DatabaseConfigId("Sys")]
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