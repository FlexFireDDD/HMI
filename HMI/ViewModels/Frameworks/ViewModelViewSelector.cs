using desktop.Exntesions;
using desktop.Views;
using System.Collections.Concurrent;
using System.Reflection;
using System.Windows;
using System.Windows.Controls;

namespace desktop.ViewModels.Frameworks;

public class ViewModelViewSelector : DataTemplateSelector
{
    public readonly string _baseViewNamespace;
    private readonly ConcurrentDictionary<string, string> _viewModelDivisionCache = new();

    public ViewModelViewSelector()
    {
        _baseViewNamespace = typeof(BaseView).Namespace!;
    }

    public override DataTemplate SelectTemplate(object item, DependencyObject container)
    {
        if (item is null) return null!;
        var viewModelName = item.GetType().Name;
        if (!_viewModelDivisionCache.TryGetValue(viewModelName, out var division))
        {
            division = item.GetType().GetCustomAttribute<DivisionAttribute>()?.Division ?? "";
            _viewModelDivisionCache[viewModelName] = division;
        }

        var viewName = viewModelName.Replace("ViewModel", "View");

        var viewType = Type.GetType($"{typeof(BaseView).Namespace}.{division}.{viewName}");

        if (viewType != null)
        {
            var view = App.ServiceProvider.GetService(viewType);
            return view is null ? throw new InvalidOperationException($"{viewType} is not be registered") : new DataTemplate { VisualTree = new FrameworkElementFactory(view.GetType()) };
        }

        return base.SelectTemplate(item, container);
    }
}