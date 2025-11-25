using HMI.DataAccess.Repository;
using HMI.Models.Frameworks;
using HMI.Services.Base;
using HMI.Services.IServices.Frameworks;

namespace HMI.Services.ServiceImplements.Frameworks;

public class LogService : BaseService<Log>, ILogService
{
    public LogService(IBaseRepository<Log> logRepo) : base(logRepo)
    {

    }
}
