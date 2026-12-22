using System.Diagnostics;
using ATIS.Views.Base;
using Microsoft.UI.Xaml.Input;
using Microsoft.UI.Xaml.Media;

namespace ATIS.Views.Modules.Tbl90Reference;

public sealed partial class Tbl90ReferenceParentControl : UserControl
{
    public Tbl90ReferenceViewModel? ViewModel => DataContext as Tbl90ReferenceViewModel;
    private void ReferenceMenuFlyout_Opening(object sender, object e)
        => FlyoutCommands.Set((MenuFlyout)sender, ViewModel ?? throw new InvalidOperationException("The Reference view model is not available."));

    public Tbl90ReferenceParentControl()
    {
        InitializeComponent();
        ListRowHeightDiagnostics.Attach(ReferenceListView, "Reference");
    }

    private void ReferenceListView_RightTapped(object sender, RightTappedRoutedEventArgs e)
    {
        if (sender is not ListView listView)
            return;

        var container = FindAncestor<ListViewItem>(e.OriginalSource as DependencyObject);
        if (container is null)
            return;

        listView.SelectedItem = listView.ItemFromContainer(container);
        e.Handled = true;
    }

    private static T? FindAncestor<T>(DependencyObject? current) where T : DependencyObject
    {
        while (current != null)
        {
            if (current is T match)
                return match;

            current = VisualTreeHelper.GetParent(current);
        }
        return null;
    }
}
