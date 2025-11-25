using HMI.DataAccess.Repository;
using HMI.DataAccess.UnitOfWork;
using HMI.Exntesions;
using HMI.Models.Base;
using HMI.Services.Base;
using HMI.Services.IServices.Businesses;
using HMI.Services.IServices.Frameworks;
using HMI.Services.ServiceImplements.Businesses;
using HMI.Services.ServiceImplements.Frameworks;
using HMI.ViewModels;
using HMI.ViewModels.Businesses;
using HMI.ViewModels.Frameworks;
using HMI.Views;
using HMI.Views.Businesses;
using HMI.Views.Frameworks;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Serilog;
using System.Reflection;
using System.Windows;

namespace HMI;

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
        services.AddSingleton<AppSettingViewModel>();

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