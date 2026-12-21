
//    Tbl87GeographicPage Skriptdatum:  13.09.2026  10:32    

using ATIS.Models;
using ATIS.Views.Base;

namespace ATIS.Views.Modules.Tbl87Geographic;

public sealed partial class Tbl87GeographicPage : Page
{
    public Tbl87GeographicViewModel ViewModel { get; }
    private bool _hasCompletedInitialLoad;

    // ---------------------------------------------------------
    // CONSTRUCTOR
    // ---------------------------------------------------------
    public Tbl87GeographicPage()
    {
        NavigationCacheMode = NavigationCacheMode.Required;
        ViewModel = App.GetService<Tbl87GeographicViewModel>();
        InitializeComponent();
        DataContext = ViewModel;

        Loaded += GeographicPage_Loaded;
    }

    private Tbl87GeographicViewModel Vm => (Tbl87GeographicViewModel)DataContext;

    private void GeographicMenuFlyout_Opening(object sender, object e)
        => FlyoutCommands.Set((MenuFlyout)sender, Vm, Vm.CanDelete);

    // ---------------------------------------------------------
    // PAGE LOADED
    // ---------------------------------------------------------
    private async void GeographicPage_Loaded(object sender, RoutedEventArgs e)
    {
        Loaded -= GeographicPage_Loaded;

        await ViewModel.LoadAsync();

        await Task.Delay(50);
        SearchBox.Focus(FocusState.Programmatic);
        SimpleLog.Info("Geographicansicht initialisiert.");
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

        if (!_hasCompletedInitialLoad)
            return;

        await ViewModel.LoadSpeciesLookupAsync();
        await ViewModel.LoadCountryLookupAsync();
    }


}
