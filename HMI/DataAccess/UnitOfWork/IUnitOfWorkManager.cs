using SqlSugar;

namespace HMI.DataAccess.UnitOfWork;

public interface IUnitOfWorkManager
{
    SqlSugarScope GetSqlSugarScope();
    int TranCount { get; }
    UnitOfWork CreateUnitOfWork();
    void BeginTran();
    void CommitTran();
    void RollBackTran();
}