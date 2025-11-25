using HMI.ViewModels.Base;

namespace HMI.Services.IServices.Frameworks;

public interface INavigationService
{
    void NavigateTo<TViewModel>() where TViewModel : BaseViewModel;
    event Action<BaseViewModel> OnViewModelChanged;
}