using ATIS.Views.Base;
//    Tbl84SynonymEditControl Skriptdatum:  13.09.2026  10:32    

namespace ATIS.Views.Modules.Tbl84Synonym;

public sealed partial class Tbl84SynonymEditControl : UserControl
{
    public Tbl84SynonymViewModel? ViewModel => DataContext as Tbl84SynonymViewModel;
    // ---------------------------------------------------------
    // CONSTRUCTOR
    // ---------------------------------------------------------

    public Tbl84SynonymEditControl()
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
        DependencyProperty.Register(nameof(IsSpeciesSelectionEnabled), typeof(bool),
            typeof(Tbl84SynonymEditControl), new PropertyMetadata(false));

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
        if (item == null || item.SynonymId != 0)
            return;

        DispatcherQueue.TryEnqueue(Microsoft.UI.Dispatching.DispatcherQueuePriority.Low, () =>
        {
            if (IsLoaded && ReferenceEquals(Item, item) && item.SynonymId == 0)
                InfoBox.Focus(FocusState.Programmatic);
        });
    }

    // ---------------------------------------------------------
    //      DEPENDENCY PROPERTY: ITEM
    // ---------------------------------------------------------

    public Models.Tbl84Synonym? Item
    {
        get => (Models.Tbl84Synonym?)GetValue(ItemProperty);
        set => SetValue(ItemProperty, value);
    }

    public static readonly DependencyProperty ItemProperty =
        DependencyProperty.Register(
            nameof(Item),
            typeof(Models.Tbl84Synonym),
            typeof(Tbl84SynonymEditControl),
            new PropertyMetadata(null, OnItemChanged));

    private static void OnItemChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        var control = (Tbl84SynonymEditControl)d;
        var item = e.NewValue as Models.Tbl84Synonym;

        control.ApplyItem(item);
        if (control.IsLoaded)
            control.FocusInfoForNewItem();
    }

    // ---------------------------------------------------------                    
    // APPLY ITEM
    // ---------------------------------------------------------                   

    private void ApplyItem(Models.Tbl84Synonym? newItem)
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
    // Synonym NAME VALIDATION
    // ---------------------------------------------------------                   

    private void SynonymNameBox_OnTextChanged(object sender, TextChangedEventArgs e)
    {
        UpdateValidationState(SynonymNameBox, Item?.HasSynonymNameError ?? false);
    }

    private void SynonymNameBox_OnLoaded(object sender, RoutedEventArgs e)
    {
        UpdateValidationState(SynonymNameBox, Item?.HasSynonymNameError ?? false);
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
    // AUTHOR YEAR VALIDATION
    // ---------------------------------------------------------                   

    private void AuthorYearBox_OnTextChanged(object sender, TextChangedEventArgs e)
    {
        UpdateValidationState(AuthorYearBox, Item?.HasAuthorYearError ?? false);
    }

    private void AuthorYearBox_OnLoaded(object sender, RoutedEventArgs e)
    {
        UpdateValidationState(AuthorYearBox, Item?.HasAuthorYearError ?? false);
    }

    // ---------------------------------------------------------
    //  Info
    // ---------------------------------------------------------

    private void InfoBox_OnLoaded(object sender, RoutedEventArgs e)
        => UpdateValidationState(InfoBox, Item?.HasInfoError ?? false);

    private void InfoBox_OnTextChanged(object sender, TextChangedEventArgs e)
        => UpdateValidationState(InfoBox, Item?.HasInfoError ?? false);

}
