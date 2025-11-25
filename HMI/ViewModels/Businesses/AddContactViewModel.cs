using desktop.Exntesions;
using desktop.Models;
using desktop.Services.IServices.Businesses;
using desktop.Services.IServices.Frameworks;
using desktop.ViewModels.Base;
using HandyControl.Controls;

namespace desktop.ViewModels.Businesses;

[Division(nameof(Businesses))]
public class AddContactViewModel : BaseViewModel
{
    private readonly IContactService _contactService;
    private readonly INavigationService _navigationService;

    public Contact NewContact { get; set; }
    public RelayCommand SaveContactCommand { get; }

    public AddContactViewModel(IContactService contactService, INavigationService navigationService)
    {
        NewContact = new Contact();
        _contactService = contactService;
        _navigationService = navigationService;
        SaveContactCommand = new RelayCommand(async () => await SaveContact());
    }

    private async Task SaveContact()
    {
        var row = await _contactService.CreateAsync(NewContact);
        if (row == 1)
        {
            Growl.Success("操作成功", "GlobalMsg");
            _navigationService.NavigateTo<ContactListViewModel>();
        }
        else
        {
            Growl.Error("操作失败", "GlobalMsg");
        }

        //var rows = Enumerable.Range(0, 100).Select(t => new Contact { Name = $"Name {t}", Phone = $"123-456-{t:D4}", Email = $"email{t}@example.com" });
        //await _appSettingService.CreateListAndReturnPksAsync<int>(rows.ToList());

    }
}