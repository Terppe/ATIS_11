
using ATIS.Models;
using ATIS.Views.Base;

namespace ATIS.Views.Modules.Tbl90Reference;
public sealed partial class Tbl90ReferencePage : Page
{
    public Tbl90ReferenceViewModel ViewModel { get; }
    private bool _hasCompletedInitialLoad;

    // ---------------------------------------------------------
    // CONSTRUCTOR
    // ---------------------------------------------------------
    public Tbl90ReferencePage()
    {
        NavigationCacheMode = NavigationCacheMode.Required;
        InitializeComponent();

        ViewModel = App.GetService<Tbl90ReferenceViewModel>();
        DataContext = ViewModel;

        Loaded += Tbl90ReferencePage_Loaded;
    }
    private Tbl90ReferenceViewModel Vm => (Tbl90ReferenceViewModel)DataContext;

    private void ReferenceMenuFlyout_Opening(object sender, object e)
        => FlyoutCommands.Set((MenuFlyout)sender, Vm);

    // ---------------------------------------------------------
    // PAGE LOADED
    // ---------------------------------------------------------
    private async void Tbl90ReferencePage_Loaded(object sender, RoutedEventArgs e)
    {
        Loaded -= Tbl90ReferencePage_Loaded;

        await ViewModel.LoadAsync();

        await Task.Delay(50);
        SearchBox.Focus(FocusState.Programmatic);
        SimpleLog.Info("Referenceansicht initialisiert.");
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
            await ViewModel.LoadReferenceLookupsAsync();
    }

}
