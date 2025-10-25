using desktop.Exntesions;
using desktop.Services.IServices.Frameworks;
using desktop.ViewModels.Base;
using desktop.ViewModels.Businesses;
using HandyControl.Controls;
using Microsoft.Extensions.DependencyInjection;

namespace desktop.ViewModels.Frameworks;

[Division(nameof(Frameworks))]
public class MainViewModel : BaseViewModel
{
    public RelayCommand NavigateToContactListCommand { get; }
    public RelayCommand NavigateToAddContactCommand { get; }
    public RelayCommand NavigateToStatusPotsCommand { get; }
    public RelayCommand NavigateToLoginCommand { get; }
    public RelayCommand NavigateToHistoryCommand { get; }
    public RelayCommand NavigateToAppSettingCommand { get; }
    public RelayCommand<Drawer> ShowLeftSideDrawerCommand { get; }

    public StatusPotsViewModel StatusPotsViewModel
    {
        get
        {
            return App.ServiceProvider.GetRequiredService<StatusPotsViewModel>();
        }
    }

    private BaseViewModel _currentViewModel;

    public BaseViewModel CurrentViewModel
    {
        get => _currentViewModel;
        set
        {
            _currentViewModel = value;
            OnPropertyChanged(nameof(CurrentViewModel));
        }
    }

    public MainViewModel(INavigationService navigationService)
    {
        NavigateToContactListCommand = new RelayCommand(navigationService.NavigateTo<ContactListViewModel>);
        NavigateToAddContactCommand = new RelayCommand(navigationService.NavigateTo<AddContactViewModel>);
        NavigateToStatusPotsCommand = new RelayCommand(navigationService.NavigateTo<StatusPotsViewModel>);
        NavigateToLoginCommand = new RelayCommand(navigationService.NavigateTo<LoginViewModel>);
        NavigateToHistoryCommand = new RelayCommand(navigationService.NavigateTo<LogViewModel>);
        NavigateToAppSettingCommand = new RelayCommand(navigationService.NavigateTo<AppSettingViewModel>);
        ShowLeftSideDrawerCommand = new RelayCommand<Drawer>(ShowLeftSideDrawer);

        navigationService.OnViewModelChanged += viewModel => CurrentViewModel = viewModel;
        navigationService.NavigateTo<ContactListViewModel>();
    }

    private void ShowLeftSideDrawer(Drawer drawer)
    {
        drawer.IsOpen = !drawer.IsOpen;
    }
}