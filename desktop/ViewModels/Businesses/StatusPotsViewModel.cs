using desktop.Exntesions;
using desktop.ViewModels.Base;
using Microsoft.Extensions.DependencyInjection;

namespace desktop.ViewModels.Businesses;

[Division(nameof(Businesses))]
public class StatusPotsViewModel : BaseViewModel
{
    private bool _isBlinking;

    public bool IsBlinking
    {
        get => _isBlinking;
        set
        {
            _isBlinking = value;
            OnPropertyChanged();
        }
    }

    private bool _isRedBlinking;

    public bool IsRedBlinking
    {
        get => _isRedBlinking;
        set
        {
            _isRedBlinking = value;
            OnPropertyChanged();
        }
    }

    private bool _isGreenBlinking;

    public bool IsGreenBlinking
    {
        get => _isGreenBlinking;
        set
        {
            _isGreenBlinking = value;
            OnPropertyChanged();
        }
    }

    private bool _isGrayBlinking;

    public bool IsGrayBlinking
    {
        get => _isGrayBlinking;
        set
        {
            _isGrayBlinking = value;
            OnPropertyChanged();
        }
    }

    public StatusPotsViewModel()
    {
        //IsGreenBlinking = true;
        //IsRedBlinking = true;
        //IsGrayBlinking = true;
    }

    public void Warning()
    {
        //var statusPotsViewModel = App.ServiceProvider.GetRequiredService<StatusPotsViewModel>();
        IsGreenBlinking = true;
        IsRedBlinking = true;
        IsGrayBlinking = true;
    }

    public void Success()
    {
        IsBlinking = true;
        //var statusPotsViewModel = App.ServiceProvider.GetRequiredService<StatusPotsViewModel>();
        _isGreenBlinking = true;
        IsRedBlinking = true;
        IsGrayBlinking = true;
    }

    public void Error()
    {
        //var statusPotsViewModel = App.ServiceProvider.GetRequiredService<StatusPotsViewModel>();
        IsGreenBlinking = false;
        IsRedBlinking = true;
        IsGrayBlinking = false;
    }
}