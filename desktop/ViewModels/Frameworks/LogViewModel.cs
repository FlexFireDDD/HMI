using desktop.Exntesions;
using desktop.Models.Frameworks;
using desktop.Services.IServices.Frameworks;
using desktop.ViewModels.Base;
using HandyControl.Controls;
using System.Collections.ObjectModel;
using System.IO;
using System.Text;

namespace desktop.ViewModels;

[Division(nameof(Frameworks))]
public class LogViewModel : BaseViewModel
{
    private readonly ILogService _logService;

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

    public ObservableCollection<Log> AllDatas { get; set; }

    public ObservableCollection<Log> CurDatas { get; set; }

    public RelayCommand<object> ExportToCSVCommand { get; }
    public RelayCommand NextPageCommand { get; }
    public RelayCommand PreviousPageCommand { get; }

    public LogViewModel(ILogService logService)
    {
        _logService = logService;
        AllDatas = new ObservableCollection<Log>();
        CurDatas = new ObservableCollection<Log>();

        NextPageCommand = new RelayCommand(NextPage, () => CurrentPage < TotalPages);
        PreviousPageCommand = new RelayCommand(PreviousPage, () => CurrentPage > 1);
        ExportToCSVCommand = new RelayCommand<object>(ExportToCSV);
        _ = LoadList();
        Update();
    }

    private async Task LoadList()
    {
        var logs = await _logService.GetListAsync();

        if (logs != null && logs.Any())
        {
            logs = logs.OrderByDescending(log => log.OccurredTime).ToList();
            AllDatas.Clear();
            foreach (var log in logs)
            {
                AllDatas.Add(log);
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
        if (list is ObservableCollection<Log> _logs && _logs.Count > 0)
        {
            var fileContent = string.Join("\r\n", _logs.Select(t => $"{t.Id},{t.Message},{t.Location},{t.Level},{t.OccurredTime}"));
            var directory = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "ExportFiles");
            if (!Directory.Exists(directory)) Directory.CreateDirectory(directory);
            var filePath = Path.Combine(directory, $"{DateTime.Now:yyyyMMdd_HHmmss}.csv");
            bool isAppend = !File.Exists(filePath);

            if (OperatingSystem.IsWindows())
            {
                using var writer = new StreamWriter(filePath, true, new UTF8Encoding(true));
                if (isAppend)
                {
                    var header = ExportHelper.GetCSVHeader<Log>();
                    writer.WriteLine(header);
                }

                writer.Write(fileContent);
            }
            else
            {
                using var writer = new StreamWriter(filePath, true);
                if (isAppend)
                {
                    var header = ExportHelper.GetCSVHeader<Log>();
                    writer.WriteLine(header);
                }

                writer.Write(fileContent);
            }

            Growl.Success($"当前页面内容已保存到文件{filePath}");
        }
        else
        {
            Growl.Warning("当前页面无内容");
        }
    }
}