using desktop.DataAccess.Repository;
using desktop.Models.Frameworks;
using desktop.Services.Base;
using desktop.Services.IServices.Frameworks;

namespace desktop.Services.ServiceImplements.Frameworks;

public class LogService : BaseService<Log>, ILogService
{
    public LogService(IBaseRepository<Log> logRepo) : base(logRepo)
    {

    }
}
