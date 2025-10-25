using desktop.Exntesions;
using desktop.Models.Frameworks;
using desktop.Services.IServices.Frameworks;
using desktop.ViewModels.Base;
using HandyControl.Controls;
using System.Collections.ObjectModel;
using System.IO;

namespace desktop.ViewModels;

[Division(nameof(Frameworks))]
public class AppSettingViewModel : BaseViewModel
{
    private readonly IAppSettingService _appSettingService;

    private int _pageSize = 10;
    public int PageSize
    {
        get => _pageSize;
        set
        {
            _pageSize = value;
            OnPropertyChanged(nameof(PageSize));
        }
    }

    private int _currentPage = 1;
    public int CurrentPage
    {
        get => _currentPage;
        set
        {
            _currentPage = value;
            OnPropertyChanged(nameof(CurrentPage));
            Update();

            NextPageCommand.RaiseCanExecuteChanged();
            PreviousPageCommand.RaiseCanExecuteChanged();
        }
    }

    private int _totalPages;
    public int TotalPages
    {
        get => _totalPages;
        set
        {
            _totalPages = value;
            OnPropertyChanged(nameof(TotalPages));
        }
    }

    public ObservableCollection<AppSetting> AllDatas { get; set; }

    public ObservableCollection<AppSetting> CurDatas { get; set; }

    public RelayCommand<object> ExportToCSVCommand { get; }
    public RelayCommand NextPageCommand { get; }
    public RelayCommand PreviousPageCommand { get; }

    public AppSettingViewModel(IAppSettingService appSettingService)
    {
        _appSettingService = appSettingService;
        AllDatas = new ObservableCollection<AppSetting>();
        CurDatas = new ObservableCollection<AppSetting>();

        NextPageCommand = new RelayCommand(NextPage, () => CurrentPage < TotalPages);
        PreviousPageCommand = new RelayCommand(PreviousPage, () => CurrentPage > 1);
        ExportToCSVCommand = new RelayCommand<object>(ExportToCSV);
        _ = LoadList();
        Update();
    }

    private async Task LoadList()
    {
        var allDatas = await _appSettingService.GetListAsync();
        AllDatas.Clear();
        if (allDatas != null && allDatas.Any())
        {
            foreach (var contact in allDatas)
            {
                AllDatas.Add(contact);
            }
        }
        TotalPages = AllDatas.Count <= 0 ? 1 : (int)Math.Ceiling((double)AllDatas.Count / _pageSize);
    }

    private void Update()
    {
        CurDatas.Clear();
        var items = AllDatas.Skip((_currentPage - 1) * _pageSize).Take(_pageSize);
        foreach (var item in items)
        {
            CurDatas.Add(item);
        }
    }

    private void NextPage()
    {
        if (CurrentPage < TotalPages)
        {
            CurrentPage++;
        }
    }

    private void PreviousPage()
    {
        if (CurrentPage > 1)
        {
            CurrentPage--;
        }
    }

    private static void ExportToCSV(object list)
    {
        if (list is ObservableCollection<AppSetting> _datas && _datas.Count > 0)
        {
            var fileContent = string.Join("\r\n", _datas.Select(t => $"{t.Id},{t.GroupName},{t.Name},{t.Value}"));
            var directory = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "ExportFiles");
            if (!Directory.Exists(directory)) Directory.CreateDirectory(directory);
            var filePath = Path.Combine(directory, $"{DateTime.Now:yyyyMMdd_HHmmss}.csv");
            bool isAppend = !File.Exists(filePath);
            using var writer = new StreamWriter(filePath, true);

            if (isAppend)
            {
                writer.WriteLine(ExportHelper.GetCSVHeader<Log>());
            }

            writer.Write(fileContent);

            Growl.Success($"当前页面内容已保存到文件{filePath}");
        }
        else
        {
            Growl.Warning("当前页面无内容");
        }
    }
}