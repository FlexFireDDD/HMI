using HMI.Models;
using HMI.Services.Base;

namespace HMI.Services.IServices.Frameworks;

public interface IAppVersionService : IBaseService<AppVersion>
{
    Task<string> GetCurrentVersion();
}