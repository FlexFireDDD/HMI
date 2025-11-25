using desktop.Exntesions;
using desktop.Services.IServices.Frameworks;
using desktop.ViewModels.Businesses;
using desktop.ViewModels.Frameworks;
using desktop.Views.Businesses;
using HandyControl.Controls;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Identity.Client;
using System.Windows;
using System.Windows.Controls;
using MessageBox = HandyControl.Controls.MessageBox;
using Window = System.Windows.Window;

namespace desktop.Views;

public partial class MainWindow : Window
{
    private readonly ILogService _logService;
    public MainWindow()
    {
        DataContext = App.ServiceProvider.GetRequiredService<MainViewModel>();
        InitializeComponent();
        Loaded += MainWindow_Loaded;
        _logService = App.ServiceProvider.GetRequiredService<ILogService>();
    }

    private async void MainWindow_Loaded(object sender, RoutedEventArgs e)
    {
        if (App.Configuration.GetValue("UpdateConfig:EnableDetectUpdate", false))
        {
            //TODO:启动时检查更新，待测试
            var curVersion = await App.ServiceProvider.GetRequiredService<IAppVersionService>().GetCurrentVersion();
            try
            {
                var serverVersion = await UpdateHelper.GetServerVersionAsync(); // 从服务器获取版本号
                if (serverVersion != curVersion &&
                    MessageBox.Show("有新版本可用，是否更新？", "更新", MessageBoxButton.YesNo) == MessageBoxResult.Yes)
                {
                    // 下载更新
                    await UpdateHelper.DownloadUpdateAsync();
                    // 安装更新
                    UpdateHelper.InstallUpdate(Application.Current);
                }
            }
            catch (Exception ex)
            {
                var msg = $"更新失败：{ex.Message}";
                Growl.Error(msg, "GlobalMsg");
                await _logService.CreateAsync(Models.Frameworks.Log.Create(msg, "GlobalMsg", LogLevel.Error));
            }
        }

        Growl.Info("主界面加载完成", "GlobalMsg");
        await _logService.CreateAsync(Models.Frameworks.Log.Create("主界面加载完成", "GlobalMsg", LogLevel.Info));
    }

    private void OpenDialog(object sender, RoutedEventArgs routedEventArgs)
    {
        var dialog = App.ServiceProvider.GetRequiredService<CustomDialog>();
        dialog.DataContext = new CustomDialogViewModel(
            "Test",
            closeCommand: () => dialog.Close(),
            cancelCommand: () => dialog.Close(),
            confirmCommand: () =>
            {
                MessageBox.Show("confirmed!");
                dialog.Close();
            });
        dialog.DialogContent = new StackPanel
        {
            Children =
            {
                new TextBlock { Text = "This is a sample content inside the dialog." },
                new System.Windows.Controls.TextBox { Width = 200, Margin = new Thickness(5) }
            }
        };
        dialog.Owner = this;
        dialog.ShowDialog();
    }

    private void LogBtn_Click(object sender, RoutedEventArgs e)
    {
        Growl.Info("历史日志开发中。。。", "GlobalMsg");
    }
}