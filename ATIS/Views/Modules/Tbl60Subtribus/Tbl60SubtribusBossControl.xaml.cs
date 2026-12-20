using ATIS.Views.Base;
using Microsoft.UI.Xaml.Input;
using Microsoft.UI.Xaml.Media;

//    Tbl60SubtribusBossControl Skriptdatum:  25.06.2026  10:32    

namespace ATIS.Views.Modules.Tbl60Subtribus;

public sealed partial class Tbl60SubtribusBossControl : UserControl
{
    public Tbl60SubtribusViewModel? ViewModel => DataContext as Tbl60SubtribusViewModel;

    private void TaxonMenuFlyout_Opening(object sender, object e)
    {
        var viewModel = ViewModel ?? throw new InvalidOperationException("The Subtribus view model is not available.");
        var menu = (MenuFlyout)sender;
        FlyoutCommands.Set(menu, viewModel);
        ((MenuFlyoutItem)menu.Items[4]).Command = viewModel.RefreshCommand;
    }


    // ---------------------------------------------------------
    // CONSTRUCTOR
    // ---------------------------------------------------------

    public Tbl60SubtribusBossControl()
    {
        InitializeComponent();
        Loaded += (_, __) =>
        {
            if (DataContext is Tbl60SubtribusViewModel vm)
                vm.ScrollRequested += (_, __) => ScrollToSelectedItem();
        };
    }

    // ---------------------------------------------------------
    // SCROLL TO SELECTED
    // ---------------------------------------------------------

    private void ScrollToSelectedItem()
    {
        if (DataContext is Tbl60SubtribusViewModel vm &&
            vm.SelectedItem != null)
        {
            SubtribusListView.ScrollIntoView(vm.SelectedItem);
        }
    }

    // ---------------------------------------------------------                   
    // RIGHT_TAPPED
    // ---------------------------------------------------------                   

    private void SubtribusListView_RightTapped(object sender, RightTappedRoutedEventArgs e)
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
