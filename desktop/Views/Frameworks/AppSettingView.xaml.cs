using desktop.ViewModels;
using Microsoft.Extensions.DependencyInjection;
using System.Windows.Controls;

namespace desktop.Views.Frameworks;

public partial class AppSettingView : UserControl
{
    public AppSettingView()
    {
        InitializeComponent();
        DataContext = App.ServiceProvider.GetRequiredService<AppSettingViewModel>();
    }
}
