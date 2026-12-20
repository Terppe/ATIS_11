using System.ComponentModel;
using ATIS.Models;
using ATIS.Views.Base;
using ATIS.Views.Modules.Tbl75Species;
using ATIS.Views.Modules.Tbl78Name;
using Microsoft.UI;
using Microsoft.UI.Text;
using Microsoft.UI.Xaml.Media;


//    Tbl66GenusPage Skriptdatum:  18.08.2026  10:32    

namespace ATIS.Views.Modules.Tbl66Genus;

public sealed partial class Tbl66GenusPage : Page
{

    public Tbl66GenusViewModel ViewModel { get; }
    private bool _hasCompletedInitialLoad;

    // ---------------------------------------------------------
    // CONSTRUCTOR
    // ---------------------------------------------------------
    public Tbl66GenusPage()
    {
        NavigationCacheMode = NavigationCacheMode.Required;
        InitializeComponent();

        ViewModel = App.GetService<Tbl66GenusViewModel>();
        DataContext = ViewModel;

        Loaded += GenusPage_Loaded;
    }

    private Tbl66GenusViewModel Vm => (Tbl66GenusViewModel)DataContext;

    private void NameMenuFlyout_Opening(object sender, object e)
    {
        Tbl78NameParentControl.SetNameMenuCommands((MenuFlyout)sender, Vm.SpeciesViewModel.NameViewModel);
    }

    private void GenusMenuFlyout_Opening(object sender, object e)
        => FlyoutCommands.Set((MenuFlyout)sender, Vm);

    private void GenusCommentMenuFlyout_Opening(object sender, object e)
        => FlyoutCommands.Set((MenuFlyout)sender, Vm.GenusCommentViewModel);

    private void GenusReferenceMenuFlyout_Opening(object sender, object e)
        => FlyoutCommands.Set((MenuFlyout)sender, Vm.GenusReferenceViewModel);

    private void SpeciesMenuFlyout_Opening(object sender, object e)
        => FlyoutCommands.Set((MenuFlyout)sender, Vm.SpeciesViewModel);

    private void SpeciesCommentMenuFlyout_Opening(object sender, object e)
        => FlyoutCommands.Set((MenuFlyout)sender, Vm.SpeciesViewModel.SpeciesCommentViewModel);

    private void SpeciesReferenceMenuFlyout_Opening(object sender, object e)
        => FlyoutCommands.Set((MenuFlyout)sender, Vm.SpeciesViewModel.SpeciesReferenceViewModel);

    private void ImageMenuFlyout_Opening(object sender, object e)
        => FlyoutCommands.Set((MenuFlyout)sender, Vm.SpeciesViewModel.ImageViewModel, Vm.SpeciesViewModel.ImageViewModel.CanSave);

    private void SynonymMenuFlyout_Opening(object sender, object e)
        => FlyoutCommands.Set((MenuFlyout)sender, Vm.SpeciesViewModel.SynonymViewModel);

    private void GeographicMenuFlyout_Opening(object sender, object e)
        => FlyoutCommands.Set((MenuFlyout)sender, Vm.SpeciesViewModel.GeographicViewModel, Vm.SpeciesViewModel.GeographicViewModel.CanDelete);

    // ---------------------------------------------------------
    // PAGE LOADED
    // ---------------------------------------------------------
    private async void GenusPage_Loaded(object sender, RoutedEventArgs e)
    {
        Loaded -= GenusPage_Loaded;

        await ViewModel.LoadAsync();

        await Task.Delay(50);
        SearchBox.Focus(FocusState.Programmatic);

        Vm.SpeciesViewModel.PropertyChanged += SpeciesViewModel_PropertyChanged;

        UpdateSpeciesTabs(Vm.SpeciesViewModel.SelectedItem != null);
        PrepareCurrentTabState();
        UpdateTabButtonStates();
        UpdateDetailContentVisibility();
        SimpleLog.Info("Genusansicht initialisiert.");
        _hasCompletedInitialLoad = true;
    }

    // ---------------------------------------------------------                   
    // QUERY-SUBMITTED
    // ---------------------------------------------------------                   
    private async void SearchBox_OnQuerySubmitted(AutoSuggestBox sender, AutoSuggestBoxQuerySubmittedEventArgs args)
    {
        await ViewModel.ApplyFilterAsync(sender.Text);
    }

    // ---------------------------------------------------------                   
    // TABSTATE, STYLE, CLICK-EVENTS
    // ---------------------------------------------------------                   
    private void PrepareCurrentTabState()
    {
        switch (Vm.SelectedDetailTabIndex)
        {
            case 1:
                Vm.GenusCommentViewModel.PrepareViewState();
                break;

            case 2:
                Vm.GenusReferenceViewModel.PrepareViewState();
                break;

            case 4:
                Vm.SpeciesViewModel.SpeciesCommentViewModel.PrepareViewState();
                break;

            case 5:
                Vm.SpeciesViewModel.SpeciesReferenceViewModel.PrepareViewState();
                break;

            case 6:
                Vm.SpeciesViewModel.NameViewModel.PrepareViewState();
                break;

            case 7:
                Vm.SpeciesViewModel.ImageViewModel.PrepareViewState();
                break;

            case 8:
                Vm.SpeciesViewModel.SynonymViewModel.PrepareViewState();
                break;

            case 9:
                Vm.SpeciesViewModel.GeographicViewModel.PrepareViewState();
                break;

        }
    }
    private void SetTabButtonStyle(Button button, Border underline, bool isSelected)
    {
        button.Background = new SolidColorBrush(Colors.Transparent);
        button.FontWeight = isSelected ? FontWeights.SemiBold : FontWeights.Normal;
        underline.Background = new SolidColorBrush(isSelected ? Colors.DodgerBlue : Colors.Transparent);
    }
    private void DetailTabButton_Click(object sender, RoutedEventArgs e)
    {
        if (sender is Button button &&
            button.Tag is string tagText &&
            int.TryParse(tagText, out int index))
        {
            Vm.SelectedDetailTabIndex = index;

            PrepareCurrentTabState();
            UpdateTabButtonStates();
            UpdateDetailContentVisibility();
        }
    }

    // ------------------------------------------------------------------------------------------------------------------------
    // Species  -UNTERTABS SICHTBARKEIT UND STATUS VERWALTEN
    // ------------------------------------------------------------------------------------------------------------------------
    private void UpdateSpeciesTabs(bool hasSelection)
    {
        CommentsSpeciesTab.Visibility = hasSelection ? Visibility.Visible : Visibility.Collapsed;
        ReferencesSpeciesTab.Visibility = hasSelection ? Visibility.Visible : Visibility.Collapsed;
        NamesSpeciesTab.Visibility = hasSelection ? Visibility.Visible : Visibility.Collapsed;
        ImagesSpeciesTab.Visibility = hasSelection ? Visibility.Visible : Visibility.Collapsed;
        SynonymsSpeciesTab.Visibility = hasSelection ? Visibility.Visible : Visibility.Collapsed;
        GeographicsSpeciesTab.Visibility = hasSelection ? Visibility.Visible : Visibility.Collapsed;


        CommentsSpeciesTab.IsEnabled = hasSelection;
        ReferencesSpeciesTab.IsEnabled = hasSelection;
        NamesSpeciesTab.IsEnabled = hasSelection;
        ImagesSpeciesTab.IsEnabled = hasSelection;
        SynonymsSpeciesTab.IsEnabled = hasSelection;
        GeographicsSpeciesTab.IsEnabled = hasSelection;


        if (!hasSelection && Vm.SelectedDetailTabIndex >= 4)
            Vm.SelectedDetailTabIndex = 3;

        UpdateTabButtonStates();
        UpdateDetailContentVisibility();
    }

    private void UpdateTabButtonStates()
    {
        SetTabButtonStyle(EditGenusTab, EditGenusTabUnderline, Vm.SelectedDetailTabIndex == 0);
        SetTabButtonStyle(CommentsGenusTab, CommentsGenusTabUnderline, Vm.SelectedDetailTabIndex == 1);
        SetTabButtonStyle(ReferencesGenusTab, ReferencesGenusTabUnderline, Vm.SelectedDetailTabIndex == 2);
        SetTabButtonStyle(SpeciesTab, SpeciesTabUnderline, Vm.SelectedDetailTabIndex == 3);
        SetTabButtonStyle(CommentsSpeciesTab, CommentsSpeciesTabUnderline, Vm.SelectedDetailTabIndex == 4);
        SetTabButtonStyle(ReferencesSpeciesTab, ReferencesSpeciesTabUnderline, Vm.SelectedDetailTabIndex == 5);
        SetTabButtonStyle(NamesSpeciesTab, NamesSpeciesTabUnderline, Vm.SelectedDetailTabIndex == 6);
        SetTabButtonStyle(ImagesSpeciesTab, ImagesSpeciesTabUnderline, Vm.SelectedDetailTabIndex == 7);
        SetTabButtonStyle(SynonymsSpeciesTab, SynonymsSpeciesTabUnderline, Vm.SelectedDetailTabIndex == 8);
        SetTabButtonStyle(GeographicsSpeciesTab, GeographicsSpeciesTabUnderline, Vm.SelectedDetailTabIndex == 9);
    }

    private void UpdateDetailContentVisibility()
    {
        EditGenusContent.Visibility = Vm.SelectedDetailTabIndex == 0 ? Visibility.Visible : Visibility.Collapsed;
        CommentsGenusContent.Visibility = Vm.SelectedDetailTabIndex == 1 ? Visibility.Visible : Visibility.Collapsed;
        ReferencesGenusContent.Visibility = Vm.SelectedDetailTabIndex == 2 ? Visibility.Visible : Visibility.Collapsed;
        SpeciesContent.Visibility = Vm.SelectedDetailTabIndex == 3 ? Visibility.Visible : Visibility.Collapsed;
        CommentsSpeciesContent.Visibility = Vm.SelectedDetailTabIndex == 4 ? Visibility.Visible : Visibility.Collapsed;
        ReferencesSpeciesContent.Visibility = Vm.SelectedDetailTabIndex == 5 ? Visibility.Visible : Visibility.Collapsed;
        NamesSpeciesContent.Visibility = Vm.SelectedDetailTabIndex == 6 ? Visibility.Visible : Visibility.Collapsed;
        ImagesSpeciesContent.Visibility = Vm.SelectedDetailTabIndex == 7 ? Visibility.Visible : Visibility.Collapsed;
        SynonymsSpeciesContent.Visibility = Vm.SelectedDetailTabIndex == 8 ? Visibility.Visible : Visibility.Collapsed;
        GeographicsSpeciesContent.Visibility = Vm.SelectedDetailTabIndex == 9 ? Visibility.Visible : Visibility.Collapsed;
    }

    // ---------------------------------------------------------                  
    // PROPERTY CHANGED
    // ---------------------------------------------------------                  
    private void SpeciesViewModel_PropertyChanged(object? sender, PropertyChangedEventArgs e)
    {
        if (e.PropertyName == nameof(Tbl75SpeciesViewModel.SelectedItem))
        {
            DispatcherQueue.TryEnqueue(() =>
                UpdateSpeciesTabs(Vm.SpeciesViewModel.SelectedItem != null));
        }
    }

    // ---------------------------------------------------------         
    // NAVIGATED FROM
    // ---------------------------------------------------------
    protected override async void OnNavigatedTo(NavigationEventArgs e)
    {
        base.OnNavigatedTo(e);

        Vm.SpeciesViewModel.PropertyChanged += SpeciesViewModel_PropertyChanged;

        if (!_hasCompletedInitialLoad)
            return;

        if (Vm.SelectedDetailTabIndex == 2)
            await Vm.GenusReferenceViewModel.LoadReferenceLookupsAsync();
        else if (Vm.SelectedDetailTabIndex == 5)
            await Vm.SpeciesViewModel.SpeciesReferenceViewModel.LoadReferenceLookupsAsync();
    }

    protected override void OnNavigatedFrom(NavigationEventArgs e)
    {
        if (DataContext is Tbl66GenusViewModel vm)
            vm.SpeciesViewModel.PropertyChanged -= SpeciesViewModel_PropertyChanged;

        base.OnNavigatedFrom(e);
    }
}
