using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace desktop.Behaviors;

public static class TabItemCommandBehavior
{
    public static readonly DependencyProperty CommandProperty = DependencyProperty.RegisterAttached("Command", typeof(ICommand), typeof(TabItemCommandBehavior), new PropertyMetadata(null, OnCommandChanged));

    public static void SetCommand(DependencyObject obj, ICommand value)
    {
        obj.SetValue(CommandProperty, value);
    }

    public static ICommand GetCommand(DependencyObject obj)
    {
        return (ICommand)obj.GetValue(CommandProperty);
    }

    public static readonly DependencyProperty CommandParameterProperty = DependencyProperty.RegisterAttached("CommandParameter", typeof(object), typeof(TabItemCommandBehavior), new PropertyMetadata(null));

    public static void SetCommandParameter(DependencyObject obj, object value)
    {
        obj.SetValue(CommandParameterProperty, value);
    }

    public static object GetCommandParameter(DependencyObject obj)
    {
        return obj.GetValue(CommandParameterProperty);
    }

    private static void OnCommandChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        if (d is TabItem tabItem)
        {
            tabItem.PreviewMouseLeftButtonDown -= OnMouseDown;
            if (e.NewValue != null)
            {
                tabItem.PreviewMouseLeftButtonDown += OnMouseDown;
            }
        }
    }

    private static void OnMouseDown(object sender, MouseButtonEventArgs e)
    {
        if (sender is TabItem tabItem)
        {
            var command = GetCommand(tabItem);
            var parameters = GetCommandParameter(tabItem);
            if (command?.CanExecute(parameters) == true)
            {
                command.Execute(parameters);
            }
        }
    }
}

//public class ToggleTabItem : TabItem
//{
//    public static readonly DependencyProperty IsCheckedProperty = DependencyProperty.Register(nameof(IsChecked), typeof(bool), typeof(ToggleTabItem), new FrameworkPropertyMetadata(false, FrameworkPropertyMetadataOptions.BindsTwoWayByDefault));

//    public bool IsChecked
//    {
//        get => (bool)GetValue(IsCheckedProperty);
//        set => SetValue(IsCheckedProperty, value);
//    }

//    protected override void OnSelected(RoutedEventArgs e)
//    {
//        base.OnSelected(e);
//    }
//}