using System.Windows.Controls;
using desktop.ViewModels.Businesses;
using Microsoft.Extensions.DependencyInjection;

namespace desktop.Views.Businesses;

public partial class ContactListView : UserControl
{
    public ContactListView()
    {
        InitializeComponent();
        DataContext = App.ServiceProvider.GetRequiredService<ContactListViewModel>();
    }
}
