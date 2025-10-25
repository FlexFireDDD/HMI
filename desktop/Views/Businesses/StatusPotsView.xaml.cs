using System.Windows.Controls;
using desktop.ViewModels.Businesses;
using Microsoft.Extensions.DependencyInjection;

namespace desktop.Views.Businesses;

public partial class StatusPotsView : UserControl
{
    public StatusPotsView()
    {
        InitializeComponent();
        DataContext = App.ServiceProvider.GetRequiredService<StatusPotsViewModel>();
    }
}
