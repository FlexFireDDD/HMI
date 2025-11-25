using HMI.DataAccess.Repository;
using HMI.Models;
using HMI.Services.Base;
using HMI.Services.IServices.Businesses;

namespace HMI.Services.ServiceImplements.Businesses;

public class ContactService : BaseService<Contact>, IContactService
{
    public ContactService(IBaseRepository<Contact> contactRepo)
    {
        BaseRepo = contactRepo;
    }
}