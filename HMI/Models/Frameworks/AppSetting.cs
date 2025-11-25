using HMI.Exntesions;
using HMI.Models.Base;
using SqlSugar;

namespace HMI.Models.Frameworks;

[SugarTable(nameof(AppSetting))]
[DatabaseConfigId("Sys")]
public class AppSetting : BaseEntity
{
    [ExportIndex(1)]
    public string GroupName { get; set; } = string.Empty;

    [ExportIndex(2)]
    public string Name { get; set; } = string.Empty;

    [ExportIndex(3)]
    public string Value { get; set; } = string.Empty;

    public bool ReadOnly { get; set; } = true;
}
