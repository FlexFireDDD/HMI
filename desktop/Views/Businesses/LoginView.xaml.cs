using System.Windows.Controls;
using desktop.ViewModels.Businesses;
using Microsoft.Extensions.DependencyInjection;

namespace desktop.Views.Businesses;

public partial class LoginView : UserControl
{
    public LoginView()
    {
        InitializeComponent();
        DataContext = App.ServiceProvider.GetRequiredService<LoginViewModel>();
    }
}