using HMI.Exntesions;
using HMI.Models.Base;
using SqlSugar;

namespace HMI.Models;

[SugarTable("Contact")]
[DatabaseConfigId("Test")]
public class Contact : BaseEntity
{
    public string Name { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
}