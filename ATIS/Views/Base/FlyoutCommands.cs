namespace ATIS.Views.Base;

internal static class FlyoutCommands
{
    internal static void Set<T>(MenuFlyout menu, BaseBossListViewModel<T> viewModel, bool canDelete = true)
        where T : class
    {
        ((MenuFlyoutItem)menu.Items[0]).Command = viewModel.NewCommand;
        ((MenuFlyoutItem)menu.Items[1]).Command = viewModel.SaveCommand;
        var deleteItem = (MenuFlyoutItem)menu.Items[2];
        deleteItem.Command = viewModel.DeleteCommand;
        deleteItem.IsEnabled = canDelete;
    }
}
