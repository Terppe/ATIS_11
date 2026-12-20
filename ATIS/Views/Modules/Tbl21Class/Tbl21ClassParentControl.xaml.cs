using ATIS.Views.Base;
using Microsoft.UI.Xaml.Input;
using Microsoft.UI.Xaml.Media;


//    Tbl21ClassParentControl Skriptdatum:  15.06.2024  18:32    

namespace ATIS.Views.Modules.Tbl21Class;

public sealed partial class Tbl21ClassParentControl : UserControl
{
    public Tbl21ClassViewModel? ViewModel => DataContext as Tbl21ClassViewModel;

    private void TaxonMenuFlyout_Opening(object sender, object e)
    {
        var viewModel = ViewModel ?? throw new InvalidOperationException("The Class view model is not available.");
        var menu = (MenuFlyout)sender;
        FlyoutCommands.Set(menu, viewModel);
    }

    // ---------------------------------------------------------
    // CONSTRUCTOR
    // ---------------------------------------------------------

    public Tbl21ClassParentControl()
    {
        InitializeComponent();
        Loaded += (_, __) =>
        {
            if (DataContext is Tbl21ClassViewModel vm)
                vm.ScrollRequested += (_, __) => ScrollToSelectedItem();
        };
    }

    // ---------------------------------------------------------
    // SCROLL TO SELECTED
    // ---------------------------------------------------------

    private void ScrollToSelectedItem()
    {
        if (DataContext is Tbl21ClassViewModel vm &&
            vm.SelectedItem != null)
        {
            ClassListView.ScrollIntoView(vm.SelectedItem);
        }
    }

    // ---------------------------------------------------------                   
    // RIGHT_TAPPED
    // ---------------------------------------------------------                   

    private void ClassListView_RightTapped(object sender, RightTappedRoutedEventArgs e)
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
            if (current is T match) return match;
            current = VisualTreeHelper.GetParent(current);
        }
        return null;
    }

    // ---------------------------------------------------------
    // ITEM CLICK
    // ---------------------------------------------------------

    private void ClassListView_ItemClick(object sender, ItemClickEventArgs e)
    {
        if (DataContext is Tbl21ClassViewModel vm)
        {
            vm.SelectedItem = (Models.Tbl21Class)e.ClickedItem;
        }
    }



}
