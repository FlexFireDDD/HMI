using desktop.ViewModels;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using System.Windows;
using System.Windows.Controls;

namespace desktop.Views.Frameworks;

public partial class AppSettingView : UserControl
{
    public AppSettingView()
    {
        InitializeComponent();
        DataContext = App.ServiceProvider.GetRequiredService<AppSettingViewModel>();
        Loaded += AppSettingView_Loaded;
    }

    private void AppSettingView_Loaded(object sender, RoutedEventArgs e)
    {
        var t = App.Configuration.GetSection("DbConfigs").Get<List<DbConfig>>();
        var t1 = DataContext as AppSettingViewModel;
        //t1.
    }
}

public class DbConfig
{
    public string ConfigId { get; set; } = string.Empty;
    public string ConnectionString { get; set; } = string.Empty;
    public int DbType { get; set; }
}