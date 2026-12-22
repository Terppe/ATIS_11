using ATIS.Views.Base;
using Microsoft.UI.Xaml.Input;
using Microsoft.UI.Xaml.Media;

// To learn more about WinUI, the WinUI project structure,
// and more about our project templates, see: http://aka.ms/winui-project-info.

namespace ATIS.Views.Modules.TblMiscellaneous;

public sealed partial class TblMiscellaneousBossControl : UserControl
{
    public TblMiscellaneousViewModel? ViewModel => DataContext as TblMiscellaneousViewModel;
    private void MiscellaneousMenuFlyout_Opening(object sender, object e)
    {
        var viewModel = ViewModel ?? throw new InvalidOperationException("The Miscellaneous view model is not available.");
        var menu = (MenuFlyout)sender;
        FlyoutCommands.Set(menu, viewModel);
        ((MenuFlyoutItem)menu.Items[4]).Command = viewModel.RefreshCommand;
    }

    // ---------------------------------------------------------
    // CONSTRUCTOR
    // ---------------------------------------------------------

    public TblMiscellaneousBossControl()
    {
        InitializeComponent();
        Loaded += (_, __) =>
        {
            if (DataContext is TblMiscellaneousViewModel vm)
                vm.ScrollRequested += (_, __) => ScrollToSelectedItem();
        };
    }

    // ---------------------------------------------------------
    // SCROLL TO SELECTED
    // ---------------------------------------------------------

    private void ScrollToSelectedItem()
    {
        if (DataContext is TblMiscellaneousViewModel vm &&
            vm.SelectedItem != null)
        {
            MiscellaneousListView.ScrollIntoView(vm.SelectedItem);
        }
    }

    // ---------------------------------------------------------                   
    // RIGHT_TAPPED
    // ---------------------------------------------------------                   

    private void MiscellaneousListView_RightTapped(object sender, RightTappedRoutedEventArgs e)
    {
        if (sender is not ListView listView) return;

        var container = FindAncestor<ListViewItem>(e.OriginalSource as DependencyObject);
        if (container is null) return;

        listView.SelectedItem = listView.ItemFromContainer(container);
    }
    private static T? FindAncestor<T>(DependencyObject? current) where T : DependencyObject
    {
        while (current != null)
        {
            if (current is T match) return match;
            current = VisualTreeHelper.GetParent(current);
        }
        return null;
    }



}
