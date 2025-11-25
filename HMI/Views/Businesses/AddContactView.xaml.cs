using System.Windows.Controls;
using HMI.ViewModels.Businesses;
using Microsoft.Extensions.DependencyInjection;

namespace HMI.Views.Businesses;

public partial class AddContactView : UserControl
{
    public AddContactView()
    {
        InitializeComponent();
        DataContext = App.ServiceProvider.GetRequiredService<AddContactViewModel>();
    }
}