using HMI.Exntesions;
using SqlSugar;

namespace HMI.Models.Base;

public class BaseEntity
{
    [SugarColumn(IsPrimaryKey = true)]
    [ExportIndex(0)]
    public int Id { get; set; }
}
