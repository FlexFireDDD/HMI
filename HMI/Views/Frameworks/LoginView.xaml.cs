using System.Windows.Controls;
using HMI.ViewModels.Frameworks;
using Microsoft.Extensions.DependencyInjection;

namespace HMI.Views.Frameworks;

public partial class LoginView : UserControl
{
    public LoginView()
    {
        InitializeComponent();
        DataContext = App.ServiceProvider.GetRequiredService<LoginViewModel>();
    }
}