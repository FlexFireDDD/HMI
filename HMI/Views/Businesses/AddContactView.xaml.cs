using System.Windows.Controls;
using desktop.ViewModels.Businesses;
using Microsoft.Extensions.DependencyInjection;

namespace desktop.Views.Businesses;

public partial class AddContactView : UserControl
{
    public AddContactView()
    {
        InitializeComponent();
        DataContext = App.ServiceProvider.GetRequiredService<AddContactViewModel>();
    }
}