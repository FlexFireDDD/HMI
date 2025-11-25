using HMI.DataAccess.Repository;
using HMI.Models.Frameworks;
using HMI.Services.Base;
using HMI.Services.IServices.Frameworks;

namespace HMI.Services.ServiceImplements.Frameworks;

public class AppSettingService : BaseService<AppSetting>, IAppSettingService
{
    public AppSettingService(IBaseRepository<AppSetting> appsettingRepo) : base(appsettingRepo)
    {

    }
}
