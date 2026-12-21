using Microsoft.UI.Xaml.Controls.Primitives;
using Windows.Foundation;

namespace ATIS.Views.Base;

public sealed class DownwardComboBox : ComboBox
{
    private Popup? _popup;
    private ScrollViewer? _scrollViewer;
    private bool _updatingPlacement;

    public DownwardComboBox()
    {
        DropDownOpened += OnDropDownOpened;
        DropDownClosed += OnDropDownClosed;
        Unloaded += OnUnloaded;
    }

    protected override void OnApplyTemplate()
    {
        base.OnApplyTemplate();
        _popup = GetTemplateChild("Popup") as Popup
            ?? throw new InvalidOperationException("The ComboBox template is missing its Popup.");
        _scrollViewer = GetTemplateChild("ScrollViewer") as ScrollViewer
            ?? throw new InvalidOperationException("The ComboBox template is missing its ScrollViewer.");
    }

    private void OnDropDownOpened(object? sender, object e)
    {
        LayoutUpdated += OnLayoutUpdated;
        UpdatePlacement();
    }

    private void OnDropDownClosed(object? sender, object e)
    {
        LayoutUpdated -= OnLayoutUpdated;
    }

    private void OnUnloaded(object sender, RoutedEventArgs e)
    {
        LayoutUpdated -= OnLayoutUpdated;
    }

    private void OnLayoutUpdated(object? sender, object e) => UpdatePlacement();

    private void UpdatePlacement()
    {
        if (_updatingPlacement || !IsDropDownOpen || XamlRoot?.Content is not UIElement root ||
            _popup is null || _scrollViewer is null)
            return;

        _updatingPlacement = true;
        try
        {
            var top = TransformToVisual(root).TransformPoint(new Point(0, 0)).Y;
            var available = Math.Max(0, XamlRoot.Size.Height - top - ActualHeight);
            var scrollHeight = Math.Max(0, available - 10);
            if (Math.Abs(_scrollViewer.MaxHeight - scrollHeight) > 0.5)
                _scrollViewer.MaxHeight = scrollHeight;
            if (Math.Abs(_popup.VerticalOffset - ActualHeight) > 0.5)
                _popup.VerticalOffset = ActualHeight;
        }
        finally
        {
            _updatingPlacement = false;
        }
    }
}
