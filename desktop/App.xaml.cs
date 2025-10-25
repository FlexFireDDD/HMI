using desktop.DataAccess.Repository;
using desktop.DataAccess.UnitOfWork;
using desktop.Exntesions;
using desktop.Models.Base;
using desktop.Services.Base;
using desktop.Services.IServices.Businesses;
using desktop.Services.IServices.Frameworks;
using desktop.Services.ServiceImplements.Businesses;
using desktop.Services.ServiceImplements.Frameworks;
using desktop.ViewModels;
using desktop.ViewModels.Businesses;
using desktop.ViewModels.Frameworks;
using desktop.Views;
using desktop.Views.Businesses;
using desktop.Views.Frameworks;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Serilog;
using System.Reflection;
using System.Windows;

namespace desktop;

/// <summary>
/// Interaction logic for App.xaml
/// </summary>
public partial class App : Application
{
    public static IServiceProvider ServiceProvider { get; private set; }

    public static IConfiguration Configuration { get; private set; }

    protected override void OnStartup(StartupEventArgs e)
    {
        Configuration = new ConfigurationBuilder()
            .SetBasePath(AppDomain.CurrentDomain.BaseDirectory)
            .AddJsonFile("appsettings.json", optional: true, reloadOnChange: true)
            .Build();
        Log.Logger = new LoggerConfiguration()
            .MinimumLevel.Debug()
            .WriteTo.File("logs\\app.log", rollingInterval: RollingInterval.Day, retainedFileCountLimit: 30,
                retainedFileTimeLimit: TimeSpan.FromDays(10))
            .CreateLogger();
        var services = new ServiceCollection();
        ConfigureServices(services);
        ServiceProvider = services.BuildServiceProvider();
        ServiceProvider.InitialDb(Assembly.GetExecutingAssembly().GetTypes()
            .Where(t => t.IsSubclassOf(typeof(BaseEntity))).ToArray());
    }

    private void ConfigureServices(IServiceCollection services)
    {
        services.AddSqlSugarSetup(Configuration);
        services.AddTransient<IUnitOfWorkManager, UnitOfWorkManager>();
        services.AddTransient(typeof(IBaseRepository<>), typeof(BaseRepository<>));
        services.AddTransient(typeof(IBaseService<>), typeof(BaseService<>));
        services.AddSingleton<IContactService, ContactService>();
        services.AddSingleton<INavigationService, NavigationService>();
        services.AddSingleton<IAppVersionService, AppVersionService>();
        services.AddTransient<ILogService, LogService>();
        services.AddTransient<IAppSettingService, AppSettingService>();

        services.AddSingleton<MainViewModel>();
        services.AddTransient<ContactListViewModel>();
        services.AddTransient<AddContactViewModel>();
        services.AddTransient<StatusPotsViewModel>();
        services.AddTransient<LoginViewModel>();
        services.AddTransient<LogViewModel>();
        services.AddTransient<AppSettingViewModel>();

        services.AddTransient<CustomDialog>();
        services.AddTransient<ContactListView>();
        services.AddTransient<AddContactView>();
        services.AddTransient<StatusPotsView>();
        services.AddTransient<LoginView>();
        services.AddTransient<RoundedButton>();
        services.AddTransient<LogView>();
        services.AddTransient<AppSettingView>();

        services.AddSingleton<MainWindow>();
    }
}