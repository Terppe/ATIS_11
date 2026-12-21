
//    Tbl81ImagePage Skriptdatum:  13.09.2026  10:32    

using ATIS.Models;
using ATIS.Views.Base;

namespace ATIS.Views.Modules.Tbl81Image;

public sealed partial class Tbl81ImagePage : Page
{
    public Tbl81ImageViewModel ViewModel { get; }
    private bool _hasCompletedInitialLoad;

    // ---------------------------------------------------------
    // CONSTRUCTOR
    // ---------------------------------------------------------
    public Tbl81ImagePage()
    {
        NavigationCacheMode = NavigationCacheMode.Required;
        InitializeComponent();

        ViewModel = App.GetService<Tbl81ImageViewModel>();
        DataContext = ViewModel;

        Loaded += ImagePage_Loaded;
    }

    private Tbl81ImageViewModel Vm => (Tbl81ImageViewModel)DataContext;

    private void ImageMenuFlyout_Opening(object sender, object e)
        => FlyoutCommands.Set((MenuFlyout)sender, Vm, Vm.CanSave);

    // ---------------------------------------------------------
    // PAGE LOADED
    // ---------------------------------------------------------
    private async void ImagePage_Loaded(object sender, RoutedEventArgs e)
    {
        Loaded -= ImagePage_Loaded;

        await ViewModel.LoadAsync();

        await Task.Delay(50);
        SearchBox.Focus(FocusState.Programmatic);
        SimpleLog.Info("Imageansicht initialisiert.");
        _hasCompletedInitialLoad = true;

    }

    // ---------------------------------------------------------                   
    // QUERY-SUBMITTED
    // ---------------------------------------------------------                   
    private async void SearchBox_OnQuerySubmitted(AutoSuggestBox sender, AutoSuggestBoxQuerySubmittedEventArgs args)
    {
        await ViewModel.ApplyFilterAsync(sender.Text);
    }

    protected override async void OnNavigatedTo(NavigationEventArgs e)
    {
        base.OnNavigatedTo(e);

        if (_hasCompletedInitialLoad)
        {
            await ViewModel.LoadSpeciesLookupAsync();
            await ViewModel.LoadAssociationChoicesAsync();
        }
    }

}

