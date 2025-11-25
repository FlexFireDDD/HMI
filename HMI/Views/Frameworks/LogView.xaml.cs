using desktop.ViewModels;
using Microsoft.Extensions.DependencyInjection;
using System.Windows.Controls;

namespace desktop.Views.Frameworks;

public partial class LogView : UserControl
{
    public LogView()
    {
        InitializeComponent();
        DataContext = App.ServiceProvider.GetRequiredService<LogViewModel>();
    }
}
