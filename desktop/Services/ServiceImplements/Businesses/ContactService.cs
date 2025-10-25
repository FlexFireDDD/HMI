using desktop.DataAccess.Repository;
using desktop.Models;
using desktop.Services.Base;
using desktop.Services.IServices.Businesses;

namespace desktop.Services.ServiceImplements.Businesses;

public class ContactService : BaseService<Contact>, IContactService
{
    public ContactService(IBaseRepository<Contact> contactRepo)
    {
        BaseRepo = contactRepo;
    }
}