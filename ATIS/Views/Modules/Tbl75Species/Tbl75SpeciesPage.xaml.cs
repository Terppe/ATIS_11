using System.ComponentModel;
using ATIS.Models;
using ATIS.Views.Base;
using ATIS.Views.Modules.Tbl78Name;
using ATIS.Views.Modules.Tbl81Image;
using ATIS.Views.Modules.Tbl84Synonym;
using ATIS.Views.Modules.Tbl87Geographic;

//    Tbl75SpeciesPage Skriptdatum:  18.08.2026  10:32    

namespace ATIS.Views.Modules.Tbl75Species;

public sealed partial class Tbl75SpeciesPage : Page
{
    public Tbl75SpeciesViewModel ViewModel { get; }
    private readonly Tbl75SpeciesTabController _tabs;
    private bool _hasCompletedInitialLoad;
    private bool _isObservingChildViewModels;

    public Tbl75SpeciesPage()
    {
        NavigationCacheMode = NavigationCacheMode.Required;
        InitializeComponent();

        ViewModel = App.GetService<Tbl75SpeciesViewModel>();
        DataContext = ViewModel;
        _tabs = new Tbl75SpeciesTabController(this, ViewModel);

        Loaded += SpeciesPage_Loaded;
    }

    private Tbl75SpeciesViewModel Vm => (Tbl75SpeciesViewModel)DataContext;

    private void SpeciesMenuFlyout_Opening(object sender, object e)
        => FlyoutCommands.Set((MenuFlyout)sender, Vm);

    private void CommentMenuFlyout_Opening(object sender, object e)
        => FlyoutCommands.Set((MenuFlyout)sender, Vm.SpeciesCommentViewModel);

    private void ReferenceMenuFlyout_Opening(object sender, object e)
        => FlyoutCommands.Set((MenuFlyout)sender, Vm.SpeciesReferenceViewModel);

    private void NameMenuFlyout_Opening(object sender, object e)
        => FlyoutCommands.Set((MenuFlyout)sender, Vm.NameViewModel);

    private void ImageMenuFlyout_Opening(object sender, object e)
        => FlyoutCommands.Set((MenuFlyout)sender, Vm.ImageViewModel, Vm.ImageViewModel.CanSave);

    private void SynonymMenuFlyout_Opening(object sender, object e)
        => FlyoutCommands.Set((MenuFlyout)sender, Vm.SynonymViewModel);

    private void GeographicMenuFlyout_Opening(object sender, object e)
        => FlyoutCommands.Set((MenuFlyout)sender, Vm.GeographicViewModel, Vm.GeographicViewModel.CanDelete);

    private async void SpeciesPage_Loaded(object sender, RoutedEventArgs e)
    {
        Loaded -= SpeciesPage_Loaded;

        await ViewModel.LoadAsync();

        await Task.Delay(50);
        SearchBox.Focus(FocusState.Programmatic);

        _tabs.UpdateNameTabs(Vm.NameViewModel.SelectedItem != null);
        _tabs.PrepareCurrentTabState();
        _tabs.UpdateTabButtonStates();
        _tabs.UpdateDetailContentVisibility();
        SimpleLog.Info("Speciesansicht initialisiert.");
        _hasCompletedInitialLoad = true;
    }

    private async void SearchBox_OnQuerySubmitted(AutoSuggestBox sender, AutoSuggestBoxQuerySubmittedEventArgs args)
    {
        await ViewModel.ApplyFilterAsync(sender.Text);
    }

    // ---------------------------------------------------------
    // TAB CLICK / STYLE
    // ---------------------------------------------------------
    private void DetailTabButton_Click(object sender, RoutedEventArgs e)
    {
        if (sender is Button button &&
            button.Tag is string tagText &&
            int.TryParse(tagText, out int index))
        {
            Vm.SelectedDetailTabIndex = index;
            _tabs.HandleTabClick(sender);
        }
    }


    // ---------------------------------------------------------
    // TAB MATRIX 0..6
    // 0 EditSpecies
    // 1 CommentsSpecies
    // 2 ReferencesSpecies
    // 3 Name
    // 4 Image
    // 5 Synonym
    // 6 Geographic
    // ---------------------------------------------------------


    private void ViewModel_PropertyChanged(object? sender, PropertyChangedEventArgs e)
    {
        if (e.PropertyName == nameof(Tbl78NameViewModel.SelectedItem))
        {
            DispatcherQueue.TryEnqueue(() =>
            {
                _tabs.UpdateNameTabs(Vm.NameViewModel.SelectedItem != null);
            });
        }
        if (e.PropertyName == nameof(Tbl81ImageViewModel.SelectedItem))
        {
            DispatcherQueue.TryEnqueue(() =>
            {
                _tabs.UpdateNameTabs(Vm.ImageViewModel.SelectedItem != null);
            });
        }
        if (e.PropertyName == nameof(Tbl84SynonymViewModel.SelectedItem))
        {
            DispatcherQueue.TryEnqueue(() =>
            {
                _tabs.UpdateNameTabs(Vm.SynonymViewModel.SelectedItem != null);
            });
        }
        if (e.PropertyName == nameof(Tbl87GeographicViewModel.SelectedItem))
        {
            DispatcherQueue.TryEnqueue(() =>
            {
                _tabs.UpdateNameTabs(Vm.GeographicViewModel.SelectedItem != null);
            });
        }

    }

    protected override async void OnNavigatedTo(NavigationEventArgs e)
    {
        base.OnNavigatedTo(e);

        if (!_isObservingChildViewModels)
        {
            Vm.NameViewModel.PropertyChanged += ViewModel_PropertyChanged;
            Vm.ImageViewModel.PropertyChanged += ViewModel_PropertyChanged;
            Vm.SynonymViewModel.PropertyChanged += ViewModel_PropertyChanged;
            Vm.GeographicViewModel.PropertyChanged += ViewModel_PropertyChanged;
            _isObservingChildViewModels = true;
        }

        if (_hasCompletedInitialLoad)
            await Vm.SpeciesReferenceViewModel.LoadReferenceLookupsAsync();
    }

    protected override void OnNavigatedFrom(NavigationEventArgs e)
    {
        if (_isObservingChildViewModels)
        {
            Vm.NameViewModel.PropertyChanged -= ViewModel_PropertyChanged;
            Vm.ImageViewModel.PropertyChanged -= ViewModel_PropertyChanged;
            Vm.SynonymViewModel.PropertyChanged -= ViewModel_PropertyChanged;
            Vm.GeographicViewModel.PropertyChanged -= ViewModel_PropertyChanged;
            _isObservingChildViewModels = false;
        }

        base.OnNavigatedFrom(e);
    }
}
