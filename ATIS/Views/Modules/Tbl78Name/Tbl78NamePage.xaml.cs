
//    Tbl78NamePage Skriptdatum:  11.09.2026  10:32    

using ATIS.Models;

namespace ATIS.Views.Modules.Tbl78Name;

public sealed partial class Tbl78NamePage : Page
{
    public Tbl78NameViewModel ViewModel { get; }
    private bool _hasCompletedInitialLoad;

    // ---------------------------------------------------------
    // CONSTRUCTOR
    // ---------------------------------------------------------
    public Tbl78NamePage()
    {
        NavigationCacheMode = NavigationCacheMode.Required;
        InitializeComponent();

        ViewModel = App.GetService<Tbl78NameViewModel>();
        DataContext = ViewModel;

        Loaded += NamePage_Loaded;
    }
    private Tbl78NameViewModel Vm => (Tbl78NameViewModel)DataContext;

    private void NameMenuFlyout_Opening(object sender, object e)
        => Tbl78NameParentControl.SetNameMenuCommands((MenuFlyout)sender, Vm);

    // ---------------------------------------------------------
    // PAGE LOADED
    // ---------------------------------------------------------
    private async void NamePage_Loaded(object sender, RoutedEventArgs e)
    {
        Loaded -= NamePage_Loaded;

        await ViewModel.LoadAsync();

        await Task.Delay(50);
        SearchBox.Focus(FocusState.Programmatic);
        SimpleLog.Info("Nameansicht initialisiert.");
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
            await ViewModel.LoadSpeciesLookupAsync();
    }


}

