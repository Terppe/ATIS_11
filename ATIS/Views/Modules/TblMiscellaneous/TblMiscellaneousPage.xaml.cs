using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices.WindowsRuntime;
using ATIS.Views.Modules.Tbl81Image;
using ATIS.Views.Modules.TblFood;
using Microsoft.UI;
using Microsoft.UI.Text;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Controls.Primitives;
using Microsoft.UI.Xaml.Data;
using Microsoft.UI.Xaml.Input;
using Microsoft.UI.Xaml.Media;
using Microsoft.UI.Xaml.Navigation;
using MimeKit;
using Windows.Foundation;
using Windows.Foundation.Collections;

// To learn more about WinUI, the WinUI project structure,
// and more about our project templates, see: http://aka.ms/winui-project-info.

namespace ATIS.Views.Modules.TblMiscellaneous;

/// <summary>
/// An empty page that can be used on its own or navigated to within a Frame.
/// </summary>
public sealed partial class TblMiscellaneousPage : Page
{
    public TblMiscellaneousViewModel ViewModel { get; }
    private bool _hasCompletedInitialLoad;
    private bool _isObservingImageViewModel;

    // ---------------------------------------------------------
    // CONSTRUCTOR
    // ---------------------------------------------------------

    public TblMiscellaneousPage()
    {
        NavigationCacheMode = NavigationCacheMode.Required;
        InitializeComponent();

        ViewModel = App.GetService<TblMiscellaneousViewModel>();
        DataContext = ViewModel;

        Loaded += TblMiscellaneousPage_Loaded;
    }

    private TblMiscellaneousViewModel Vm => (TblMiscellaneousViewModel)DataContext;

    // ---------------------------------------------------------
    // PAGE LOADED
    // ---------------------------------------------------------

    private async void TblMiscellaneousPage_Loaded(object sender, RoutedEventArgs e)
    {

        Loaded -= TblMiscellaneousPage_Loaded;

        await ViewModel.LoadAsync();

        await Task.Delay(50);
        SearchBox.Focus(FocusState.Programmatic);

        UpdateImageTabs(Vm.ImageViewModel.SelectedItem != null);
        PrepareCurrentTabState();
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
        UpdateTabButtonStates();
        UpdateDetailContentVisibility();
    }

    private void UpdateTabButtonStates()
    {
        SetTabButtonStyle(EditMiscellaneousTab, EditMiscellaneousTabUnderline, Vm.SelectedDetailTabIndex == 0);
        SetTabButtonStyle(ImageTab, ImageTabUnderline, Vm.SelectedDetailTabIndex == 1);
    }

    private void UpdateDetailContentVisibility()
    {
        EditMiscellaneousContent.Visibility = Vm.SelectedDetailTabIndex == 0 ? Visibility.Visible : Visibility.Collapsed;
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
