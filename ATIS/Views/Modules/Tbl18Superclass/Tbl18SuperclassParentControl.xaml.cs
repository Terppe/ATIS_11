using ATIS.Views.Base;
using Microsoft.UI.Xaml.Input;
using Microsoft.UI.Xaml.Media;


//    Tbl18SuperclassParentControl Skriptdatum:  15.06.2024  12:32    

namespace ATIS.Views.Modules.Tbl18Superclass;

public sealed partial class Tbl18SuperclassParentControl : UserControl
{
    public Tbl18SuperclassViewModel? ViewModel => DataContext as Tbl18SuperclassViewModel;

    private void TaxonMenuFlyout_Opening(object sender, object e)
    {
        var viewModel = ViewModel ?? throw new InvalidOperationException("The Superclass view model is not available.");
        var menu = (MenuFlyout)sender;
        FlyoutCommands.Set(menu, viewModel);
    }

    // ---------------------------------------------------------
    // CONSTRUCTOR
    // ---------------------------------------------------------

    public Tbl18SuperclassParentControl()
    {
        InitializeComponent();
        Loaded += (_, __) =>
        {
            if (DataContext is Tbl18SuperclassViewModel vm)
                vm.ScrollRequested += (_, __) => ScrollToSelectedItem();
        };
    }

    // ---------------------------------------------------------
    // SCROLL TO SELECTED
    // ---------------------------------------------------------

    private void ScrollToSelectedItem()
    {
        if (DataContext is Tbl18SuperclassViewModel vm &&
            vm.SelectedItem != null)
        {
            SuperclassListView.ScrollIntoView(vm.SelectedItem);
        }
    }

    // ---------------------------------------------------------                   
    // RIGHT_TAPPED
    // ---------------------------------------------------------                   

    private void SuperclassListView_RightTapped(object sender, RightTappedRoutedEventArgs e)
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

    private void SuperclassListView_ItemClick(object sender, ItemClickEventArgs e)
    {
        if (DataContext is Tbl18SuperclassViewModel vm)
        {
            vm.SelectedItem = (Models.Tbl18Superclass)e.ClickedItem;
        }
    }



}
