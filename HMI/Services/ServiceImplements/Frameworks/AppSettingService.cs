using desktop.DataAccess.Repository;
using desktop.Models.Frameworks;
using desktop.Services.Base;
using desktop.Services.IServices.Frameworks;

namespace desktop.Services.ServiceImplements.Frameworks;

public class AppSettingService : BaseService<AppSetting>, IAppSettingService
{
    public AppSettingService(IBaseRepository<AppSetting> appsettingRepo) : base(appsettingRepo)
    {

    }
}
