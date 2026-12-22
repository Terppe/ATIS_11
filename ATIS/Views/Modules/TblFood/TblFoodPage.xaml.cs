using System.ComponentModel;
using ATIS.Models;
using ATIS.Views.Base;
using ATIS.Views.Modules.Tbl81Image;
using Microsoft.UI;
using Microsoft.UI.Text;
using Microsoft.UI.Xaml.Media;


namespace ATIS.Views.Modules.TblFood;
public sealed partial class TblFoodPage : Page
{ public TblFoodViewModel ViewModel { get; }
    private bool _hasCompletedInitialLoad;
    private bool _isObservingImageViewModel;

    // ---------------------------------------------------------
    // CONSTRUCTOR
    // ---------------------------------------------------------

    public TblFoodPage()
    {
        NavigationCacheMode = NavigationCacheMode.Required;
        InitializeComponent();

        ViewModel = App.GetService<TblFoodViewModel>();
        DataContext = ViewModel;

        Loaded += TblFoodPage_Loaded;
    }

    private TblFoodViewModel Vm => (TblFoodViewModel)DataContext;

    private void FoodMenuFlyout_Opening(object sender, object e)
        => FlyoutCommands.Set((MenuFlyout)sender, Vm);

    private void ImageMenuFlyout_Opening(object sender, object e)
        => FlyoutCommands.Set((MenuFlyout)sender, Vm.ImageViewModel, Vm.ImageViewModel.CanSave);

    // ---------------------------------------------------------
    // PAGE LOADED
    // ---------------------------------------------------------

    private async void TblFoodPage_Loaded(object sender, RoutedEventArgs e)
    {

        Loaded -= TblFoodPage_Loaded;

        await ViewModel.LoadAsync();

        await Task.Delay(50);
        SearchBox.Focus(FocusState.Programmatic);

        UpdateImageTabs(Vm.ImageViewModel.SelectedItem != null);
        PrepareCurrentTabState();
        UpdateTabButtonStates();
        UpdateDetailContentVisibility();
        SimpleLog.Info("Foodansicht initialisiert.");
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
                Vm.ImageViewModel.PrepareViewState();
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
    // Image  -UNTERTABS SICHTBARKEIT UND STATUS VERWALTEN
    // ------------------------------------------------------------------------------------------------------------------------
    private void UpdateImageTabs(bool hasSelection)
    {
        //CommentsSubtribusTab.Visibility = hasSelection ? Visibility.Visible : Visibility.Collapsed;
        //ReferencesSubtribusTab.Visibility = hasSelection ? Visibility.Visible : Visibility.Collapsed;

        //CommentsSubtribusTab.IsEnabled = hasSelection;
        //ReferencesSubtribusTab.IsEnabled = hasSelection;

        //if (!hasSelection && Vm.SelectedDetailTabIndex >= 4)
        //    Vm.SelectedDetailTabIndex = 3;

        UpdateTabButtonStates();
        UpdateDetailContentVisibility();
    }

    private void UpdateTabButtonStates()
    {
        SetTabButtonStyle(EditFoodTab, EditFoodTabUnderline, Vm.SelectedDetailTabIndex == 0);
        SetTabButtonStyle(ImageTab, ImageTabUnderline, Vm.SelectedDetailTabIndex == 1);
    }

    private void UpdateDetailContentVisibility()
    {
        EditFoodContent.Visibility = Vm.SelectedDetailTabIndex == 0 ? Visibility.Visible : Visibility.Collapsed;
        ImageContent.Visibility = Vm.SelectedDetailTabIndex == 1 ? Visibility.Visible : Visibility.Collapsed;
    }

    // ---------------------------------------------------------                  
    // PROPERTY CHANGED
    // ---------------------------------------------------------                  
    private void ImageViewModel_PropertyChanged(object? sender, PropertyChangedEventArgs e)
    {
        if (e.PropertyName == nameof(Tbl81ImageViewModel.SelectedItem))
        {
            DispatcherQueue.TryEnqueue(() =>
            {
                UpdateImageTabs(Vm.ImageViewModel.SelectedItem != null);
            });
        }
    }

    // ---------------------------------------------------------         
    // NAVIGATED FROM
    // ---------------------------------------------------------
    protected override void OnNavigatedTo(NavigationEventArgs e)
    {
        base.OnNavigatedTo(e);

        if (!_isObservingImageViewModel)
        {
            Vm.ImageViewModel.PropertyChanged += ImageViewModel_PropertyChanged;
            _isObservingImageViewModel = true;
        }

        if (_hasCompletedInitialLoad)
        {
            UpdateImageTabs(Vm.ImageViewModel.SelectedItem != null);
            PrepareCurrentTabState();
        }
    }

    protected override void OnNavigatedFrom(NavigationEventArgs e)
    {
        if (_isObservingImageViewModel)
        {
            Vm.ImageViewModel.PropertyChanged -= ImageViewModel_PropertyChanged;
            _isObservingImageViewModel = false;
        }
        base.OnNavigatedFrom(e);
    }

}
