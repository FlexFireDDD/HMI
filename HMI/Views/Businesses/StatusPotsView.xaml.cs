using System.Windows.Controls;
using HMI.ViewModels.Businesses;
using Microsoft.Extensions.DependencyInjection;

namespace HMI.Views.Businesses;

public partial class StatusPotsView : UserControl
{
    public StatusPotsView()
    {
        InitializeComponent();
        DataContext = App.ServiceProvider.GetRequiredService<StatusPotsViewModel>();
    }
}
