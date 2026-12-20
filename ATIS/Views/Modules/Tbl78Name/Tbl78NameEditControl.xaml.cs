using ATIS.Views.Base;
//    Tbl78NameEditControl Skriptdatum:  11.09.2026  10:32    

namespace ATIS.Views.Modules.Tbl78Name;

public sealed partial class Tbl78NameEditControl : UserControl
{
    public Tbl78NameViewModel? ViewModel => DataContext as Tbl78NameViewModel;
    // ---------------------------------------------------------
    // CONSTRUCTOR
    // ---------------------------------------------------------  

    public Tbl78NameEditControl()
    {
        InitializeComponent();
        Loaded += OnControlLoaded;
    }

    public bool IsSpeciesSelectionEnabled
    {
        get => (bool)GetValue(IsSpeciesSelectionEnabledProperty);
        set => SetValue(IsSpeciesSelectionEnabledProperty, value);
    }

    public static readonly DependencyProperty IsSpeciesSelectionEnabledProperty =
        DependencyProperty.Register(
            nameof(IsSpeciesSelectionEnabled),
            typeof(bool),
            typeof(Tbl78NameEditControl),
            new PropertyMetadata(false));

    private void SpeciesCombo_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (IsSpeciesSelectionEnabled && Item is { } item &&
            e.AddedItems.Count > 0 && e.AddedItems[0] is SpeciesChoice choice)
            item.SpeciesId = choice.SpeciesId;
    }

    private void OnControlLoaded(object sender, RoutedEventArgs e) => FocusInfoForNewItem();

    private void FocusInfoForNewItem()
    {
        var item = Item;
        if (item == null || item.NameId != 0)
            return;

        DispatcherQueue.TryEnqueue(Microsoft.UI.Dispatching.DispatcherQueuePriority.Low, () =>
        {
            if (IsLoaded && ReferenceEquals(Item, item) && item.NameId == 0)
                InfoBox.Focus(FocusState.Programmatic);
        });
    }

    // ---------------------------------------------------------
    // DEPENDENCY PROPERTY: ITEM
    // ---------------------------------------------------------

    public Models.Tbl78Name? Item
    {
        get => (Models.Tbl78Name?)GetValue(ItemProperty);
        set => SetValue(ItemProperty, value);
    }

    public static readonly DependencyProperty ItemProperty =
        DependencyProperty.Register(
            nameof(Item),
            typeof(Models.Tbl78Name),
            typeof(Tbl78NameEditControl),
            new PropertyMetadata(null, OnItemChanged));

    private static void OnItemChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        var control = (Tbl78NameEditControl)d;
        var item = e.NewValue as Models.Tbl78Name;

        control.ApplyItem(item);
        if (control.IsLoaded)
            control.FocusInfoForNewItem();
    }

    // ---------------------------------------------------------                   
    // APPLY ITEM
    // ---------------------------------------------------------                   

    private void ApplyItem(Models.Tbl78Name? newItem)
    {
        // ⭐ WICHTIG:
        // KEIN DataContext-Wechsel!
        // KEIN Boss-Workflow!
        // KEIN Parent-Workflow!
        //
        // Bindings im XAML zeigen direkt auf Item.XXX
        // Deshalb bleibt diese Methode LEER.
    }

    // ---------------------------------------------------------                   
    // VALIDATION HELPER
    // ---------------------------------------------------------                   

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
    // Name NAME VALIDATION
    // ---------------------------------------------------------                   

    private void NameNameBox_OnTextChanged(object sender, TextChangedEventArgs e)
    {
        UpdateValidationState(NameNameBox, Item?.HasNameNameError ?? false);
    }

    private void NameNameBox_OnLoaded(object sender, RoutedEventArgs e)
    {
        UpdateValidationState(NameNameBox, Item?.HasNameNameError ?? false);
    }

    // ---------------------------------------------------------                   
    // VALID YEAR VALIDATION
    // ---------------------------------------------------------                   
    //private void ValidYearBox_OnTextChanged(object sender, TextChangedEventArgs e)
    //{
    //    UpdateValidationState(ValidYearBox, Item?.HasValidYearError ?? false);
    //}

    //private void ValidYearBox_OnLoaded(object sender, RoutedEventArgs e)
    //{
    //    UpdateValidationState(ValidYearBox, Item?.HasValidYearError ?? false);
    //}

    // ---------------------------------------------------------
    //  Info
    // ---------------------------------------------------------

    private void InfoBox_OnLoaded(object sender, RoutedEventArgs e)
        => UpdateValidationState(InfoBox, Item?.HasInfoError ?? false);

    private void InfoBox_OnTextChanged(object sender, TextChangedEventArgs e)
        => UpdateValidationState(InfoBox, Item?.HasInfoError ?? false);

    // ---------------------------------------------------------

    private void ComboLanguage_OnSelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        var cmb = sender as ComboBox;
        if (cmb == null)
        {
            return;
        }

        var text = ((ComboBox)sender).SelectedItem as string;
        switch (text)
        {
            case "":    //neu
                break;
            case "GER":
                break;
            case "ENG":
                break;
            case "FRA":
                break;
            case "SPA":
                break;
        }
    }
}

