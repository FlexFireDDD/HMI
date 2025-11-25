using desktop.Exntesions;
using SqlSugar;

namespace desktop.Models.Base;

public class BaseEntity
{
    [SugarColumn(IsPrimaryKey = true)]
    [ExportIndex(0)]
    public int Id { get; set; }
}
