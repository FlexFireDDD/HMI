using System.Windows.Controls;
using desktop.ViewModels.Frameworks;
using Microsoft.Extensions.DependencyInjection;

namespace desktop.Views.Frameworks;

public partial class LoginView : UserControl
{
    public LoginView()
    {
        InitializeComponent();
        DataContext = App.ServiceProvider.GetRequiredService<LoginViewModel>();
    }
}