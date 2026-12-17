using Microsoft.UI;
using Microsoft.UI.Text;
using Microsoft.UI.Xaml.Media;

//    TblUserProfilePage Skriptdatum:   10.10.2026  10:32    

namespace ATIS.Views.Modules.TblUserProfile;

public sealed partial class TblUserProfilePage : Page
{

    public TblUserProfileViewModel ViewModel { get; }
    private bool _hasCompletedInitialLoad;

    // ---------------------------------------------------------
    // CONSTRUCTOR
    // ---------------------------------------------------------
    public TblUserProfilePage()
    {
        NavigationCacheMode = NavigationCacheMode.Required;
        ViewModel = App.GetService<TblUserProfileViewModel>();
        InitializeComponent();
        DataContext = ViewModel;

        Loaded += UserProfilePage_Loaded;
    }

    private TblUserProfileViewModel Vm => (TblUserProfileViewModel)DataContext;

    // ---------------------------------------------------------
    // PAGE LOADED
    // ---------------------------------------------------------
    private async void UserProfilePage_Loaded(object sender, RoutedEventArgs e)
    {
        Loaded -= UserProfilePage_Loaded;

        await ViewModel.LoadAsync();

        await Task.Delay(50);
        SearchBox.Focus(FocusState.Programmatic);

        UpdateTabButtonStates();
        UpdateDetailContentVisibility();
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

            UpdateTabButtonStates();
            UpdateDetailContentVisibility();
        }
    }

    // ------------------------------------------------------------------------------------------------------------------------
    // NULL  -UNTERTABS SICHTBARKEIT UND STATUS VERWALTEN
    // ------------------------------------------------------------------------------------------------------------------------
    private void UpdateNULLTabs(bool hasSelection)
    {

        if (!hasSelection && Vm.SelectedDetailTabIndex >= 4)
            Vm.SelectedDetailTabIndex = 3;

        UpdateTabButtonStates();
        UpdateDetailContentVisibility();
    }

    private void UpdateTabButtonStates()
    {
        SetTabButtonStyle(EditUserProfileTab, EditUserProfileTabUnderline, Vm.SelectedDetailTabIndex == 0);
    }

    private void UpdateDetailContentVisibility()
    {
        EditUserProfileContent.Visibility = Vm.SelectedDetailTabIndex == 0 ? Visibility.Visible : Visibility.Collapsed;
    }

    protected override async void OnNavigatedTo(NavigationEventArgs e)
    {
        base.OnNavigatedTo(e);

        if (_hasCompletedInitialLoad)
            await Vm.LoadCountryLookupAsync();
    }

    // ---------------------------------------------------------                  
    // PROPERTY CHANGED
    // ---------------------------------------------------------                  
    //private void NULLViewModel_PropertyChanged(object? sender, PropertyChangedEventArgs e)
    //{
    //    if (e.PropertyName == nameof(NULLViewModel.SelectedItem))
    //    {
    //        DispatcherQueue.TryEnqueue(() =>
    //            UpdateNULLTabs(Vm.NULLViewModel.SelectedItem != null));
    //    }
    //}

    // ---------------------------------------------------------         
    // NAVIGATED FROM
    // ---------------------------------------------------------
    protected override void OnNavigatedFrom(NavigationEventArgs e)
    {
        //if (DataContext is TblUserProfileViewModel vm)
        //    vm.NULLViewModel.PropertyChanged -= NULLViewModel_PropertyChanged;

        base.OnNavigatedFrom(e);
    }



}
