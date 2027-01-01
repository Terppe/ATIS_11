using Microsoft.UI;
using Microsoft.UI.Text;
using Microsoft.UI.Xaml.Media;

namespace ATIS.Views.Modules.Tbl93Comment;

public sealed partial class Tbl93CommentEditControl : UserControl
{
    private int SelectedTabIndex = 0;
    public Tbl93CommentEditControl()
    {
        InitializeComponent();
        Loaded += OnControlLoaded;
    }

    private void OnControlLoaded(object sender, RoutedEventArgs e)
    {
        SelectTabForItem();
        UpdateTabButtonStates();
        UpdateDetailContentVisibility();
        FocusInfoForNewItem();
    }

    private static void OnItemChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        var control = (Tbl93CommentEditControl)d;
        if (!control.IsLoaded) return;
        control.SelectTabForItem();
        control.UpdateTabButtonStates();
        control.UpdateDetailContentVisibility();
        control.UpdateAllValidationStates();
        control.FocusInfoForNewItem();
    }

    private void SelectTabForItem()
    {
        if (Item is not { } item)
            return;

        if (item.SpeciesId > 0 || item.GenusId > 0)
            SelectedTabIndex = 0;
        else if (item.InfratribusId > 0 || item.SubtribusId > 0 || item.TribusId > 0 || item.SupertribusId > 0)
            SelectedTabIndex = 1;
        else if (item.InfrafamilyId > 0 || item.SubfamilyId > 0 || item.FamilyId > 0 || item.SuperfamilyId > 0)
            SelectedTabIndex = 2;
        else if (item.InfraordoId > 0 || item.SubordoId > 0 || item.OrdoId > 0 || item.LegioId > 0)
            SelectedTabIndex = 3;
        else if (item.InfraclassId > 0 || item.SubclassId > 0 || item.ClassId > 0 || item.SuperclassId > 0)
            SelectedTabIndex = 4;
        else if (item.SubphylumId > 0 || item.PhylumId > 0 || item.RegnumId > 0)
            SelectedTabIndex = 5;
    }

    private void FocusInfoForNewItem()
    {
        var item = Item;
        if (item == null || item.CommentId != 0)
            return;

        DispatcherQueue.TryEnqueue(Microsoft.UI.Dispatching.DispatcherQueuePriority.Low, () =>
        {
            if (IsLoaded && ReferenceEquals(Item, item) && item.CommentId == 0)
                InfoBox.Focus(FocusState.Programmatic);
        });
    }
    private async void DetailTabButton_Click(object sender, RoutedEventArgs e)
    {
        if (sender is Button button &&
            button.Tag is string tagText &&
            int.TryParse(tagText, out int index))
        {
            SelectedTabIndex = index;
            UpdateTabButtonStates();
            UpdateDetailContentVisibility();

        }
    }
    private void SetTabButtonStyle(Button button, Border underline, bool isSelected)
    {
        button.Background = new SolidColorBrush(Colors.Transparent);
        button.FontWeight = isSelected ? FontWeights.SemiBold : FontWeights.Normal;
        underline.Background = new SolidColorBrush(isSelected ? Colors.DodgerBlue : Colors.Transparent);
    }

    private void UpdateTabButtonStates()
    {
        SetTabButtonStyle(SpeciesGenusTab, SpeciesGenusTabUnderline, SelectedTabIndex == 0);
        SetTabButtonStyle(TribusTab, TribusTabUnderline, SelectedTabIndex == 1);
        SetTabButtonStyle(FamilyTab, FamilyTabUnderline, SelectedTabIndex == 2);
        SetTabButtonStyle(OrdoTab, OrdoTabUnderline, SelectedTabIndex == 3);
        SetTabButtonStyle(ClassTab, ClassTabUnderline, SelectedTabIndex == 4);
        SetTabButtonStyle(PhylumRegnumTab, PhylumRegnumTabUnderline, SelectedTabIndex == 5);
    }
    private void UpdateDetailContentVisibility()
    {
        SpeciesGenusGrid.Visibility = SelectedTabIndex == 0 ? Visibility.Visible : Visibility.Collapsed;
        TribusGrid.Visibility = SelectedTabIndex == 1 ? Visibility.Visible : Visibility.Collapsed;
        FamilyGrid.Visibility = SelectedTabIndex == 2 ? Visibility.Visible : Visibility.Collapsed;
        OrderGrid.Visibility = SelectedTabIndex == 3 ? Visibility.Visible : Visibility.Collapsed;
        ClassGrid.Visibility = SelectedTabIndex == 4 ? Visibility.Visible : Visibility.Collapsed;
        PhylumRegnumGrid.Visibility = SelectedTabIndex == 5 ? Visibility.Visible : Visibility.Collapsed;
    }
    private void UpdateValidationState(TextBox box, bool hasError)
    {
        if (box == null)
            return;

        if (hasError)
        {
            VisualStateManager.GoToState(box, "Invalid", true);
            return;
        }

        if (box.FocusState == FocusState.Pointer || box.FocusState == FocusState.Keyboard)
            VisualStateManager.GoToState(box, "Focused", true);
        else
            VisualStateManager.GoToState(box, "Normal", true);
    }



    // ---------------------------------------------------------
    //  DependencyProperty: Item
    // ---------------------------------------------------------

    public Models.Tbl93Comment? Item
    {
        get => (Models.Tbl93Comment?)GetValue(ItemProperty);
        set => SetValue(ItemProperty, value);
    }

    public static readonly DependencyProperty ItemProperty =
        DependencyProperty.Register(
            nameof(Item),
            typeof(Models.Tbl93Comment),
            typeof(Tbl93CommentEditControl),
            new PropertyMetadata(null, OnItemChanged));


    // Taxon pages already define the parent; only the Comment page needs the selection tabs.
    public bool ShowParentSelection
    {
        get => (bool)GetValue(ShowParentSelectionProperty);
        set => SetValue(ShowParentSelectionProperty, value);
    }

    public static readonly DependencyProperty ShowParentSelectionProperty =
        DependencyProperty.Register(
            nameof(ShowParentSelection),
            typeof(bool),
            typeof(Tbl93CommentEditControl),
            new PropertyMetadata(false));


    // ---------------------------------------------------------
    //  DependencyProperty: ViewModel
    // ---------------------------------------------------------

    public Tbl93CommentViewModel? ViewModel
    {
        get => (Tbl93CommentViewModel?)GetValue(ViewModelProperty);
        set => SetValue(ViewModelProperty, value);
    }

    public static readonly DependencyProperty ViewModelProperty =
        DependencyProperty.Register(
            nameof(ViewModel),
            typeof(Tbl93CommentViewModel),
            typeof(Tbl93CommentEditControl),
            new PropertyMetadata(null));


    // ---------------------------------------------------------
    //  Validation State Updates
    // ---------------------------------------------------------

    private void UpdateAllValidationStates()
    {
       // UpdateValidationState(ValidYearBox, Item?.HasValidYearError ?? false);
        UpdateValidationState(InfoBox, Item?.HasInfoError ?? false);
    }

    // ---------------------------------------------------------
    //  ValidYear
    // ---------------------------------------------------------

    //private void ValidYearBox_OnLoaded(object sender, RoutedEventArgs e)
    //    => UpdateValidationState(ValidYearBox, Item?.HasValidYearError ?? false);

    //private void ValidYearBox_OnTextChanged(object sender, TextChangedEventArgs e)
    //    => UpdateValidationState(ValidYearBox, Item?.HasValidYearError ?? false);

    // ---------------------------------------------------------
    //  Info
    // ---------------------------------------------------------

    private void InfoBox_OnLoaded(object sender, RoutedEventArgs e)
        => UpdateValidationState(InfoBox, Item?.HasInfoError ?? false);

    private void InfoBox_OnTextChanged(object sender, TextChangedEventArgs e)
        => UpdateValidationState(InfoBox, Item?.HasInfoError ?? false);


}
