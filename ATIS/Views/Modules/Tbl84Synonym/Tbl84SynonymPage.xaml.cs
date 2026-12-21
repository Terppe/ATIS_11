//    Tbl84SynonymPage Skriptdatum:  13.09.2026  10:32    

using ATIS.Models;
using ATIS.Views.Base;

namespace ATIS.Views.Modules.Tbl84Synonym;

public sealed partial class Tbl84SynonymPage : Page
{
    public Tbl84SynonymViewModel ViewModel { get; }
    private bool _hasCompletedInitialLoad;

    // ---------------------------------------------------------
    // CONSTRUCTOR
    // ---------------------------------------------------------
    public Tbl84SynonymPage()
    {
        NavigationCacheMode = NavigationCacheMode.Required;
        InitializeComponent();

        ViewModel = App.GetService<Tbl84SynonymViewModel>();
        DataContext = ViewModel;

        Loaded += SynonymPage_Loaded;
    }

    private Tbl84SynonymViewModel Vm => (Tbl84SynonymViewModel)DataContext;

    private void SynonymMenuFlyout_Opening(object sender, object e)
        => FlyoutCommands.Set((MenuFlyout)sender, Vm);

    // ---------------------------------------------------------
    // PAGE LOADED
    // ---------------------------------------------------------
    private async void SynonymPage_Loaded(object sender, RoutedEventArgs e)
    {
        Loaded -= SynonymPage_Loaded;

        await ViewModel.LoadAsync();

        await Task.Delay(50);
        SearchBox.Focus(FocusState.Programmatic);
        SimpleLog.Info("Synonymansicht initialisiert.");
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
