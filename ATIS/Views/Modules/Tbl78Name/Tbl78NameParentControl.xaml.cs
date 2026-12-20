using Microsoft.UI.Xaml.Input;
using Microsoft.UI.Xaml.Media;


//    Tbl78NameParentControl Skriptdatum:  11.09.2026  10:32    

namespace ATIS.Views.Modules.Tbl78Name;

public sealed partial class Tbl78NameParentControl : UserControl
{
    public Tbl78NameViewModel? ViewModel => DataContext as Tbl78NameViewModel;
    // ---------------------------------------------------------
    // CONSTRUCTOR
    // ---------------------------------------------------------

    public Tbl78NameParentControl()
    {
        InitializeComponent();
        Loaded += (_, __) =>
        {
            if (DataContext is Tbl78NameViewModel vm)
                vm.ScrollRequested += (_, __) => ScrollToSelectedItem();
        };
    }

    private void NameMenuFlyout_Opening(object sender, object e)
    {
        SetNameMenuCommands((MenuFlyout)sender, ViewModel
            ?? throw new InvalidOperationException("The Name view model is not available."));
    }

    internal static void SetNameMenuCommands(MenuFlyout menu, Tbl78NameViewModel viewModel)
    {
        ((MenuFlyoutItem)menu.Items[0]).Command = viewModel.NewCommand;
        ((MenuFlyoutItem)menu.Items[1]).Command = viewModel.SaveCommand;
        ((MenuFlyoutItem)menu.Items[2]).Command = viewModel.DeleteCommand;
    }

    // ---------------------------------------------------------
    // SCROLL TO SELECTED
    // ---------------------------------------------------------

    private void ScrollToSelectedItem()
    {
        if (DataContext is Tbl78NameViewModel vm &&
            vm.SelectedItem != null)
        {
            NameListView.ScrollIntoView(vm.SelectedItem);
        }
    }

    // ---------------------------------------------------------                   
    // RIGHT_TAPPED
    // ---------------------------------------------------------                   

    private void NameListView_RightTapped(object sender, RightTappedRoutedEventArgs e)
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

    private void NameListView_ItemClick(object sender, ItemClickEventArgs e)
    {
        if (DataContext is Tbl78NameViewModel vm)
        {
            vm.SelectedItem = (Models.Tbl78Name)e.ClickedItem;
        }
    }



}
