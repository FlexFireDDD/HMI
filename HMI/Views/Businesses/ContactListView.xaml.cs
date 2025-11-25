using System.Windows.Controls;
using HMI.ViewModels.Businesses;
using Microsoft.Extensions.DependencyInjection;

namespace HMI.Views.Businesses;

public partial class ContactListView : UserControl
{
    public ContactListView()
    {
        InitializeComponent();
        DataContext = App.ServiceProvider.GetRequiredService<ContactListViewModel>();
    }
}
