using ATIS.Views.Base;
using Microsoft.UI;
using Microsoft.UI.Text;
using Microsoft.UI.Xaml.Media;
using WinUI3Localizer;
using static ATIS.Views.Modules.Tbl87Geographic.Tbl87GeographicViewModel;

//    Tbl87GeographicEditControl Skriptdatum:  13.09.2026  10:32    

namespace ATIS.Views.Modules.Tbl87Geographic;

public sealed partial class Tbl87GeographicEditControl : UserControl
{
    #region Nested types / constants

    private static readonly Dictionary<string, (double Latitude, double Longitude, double ZoomLevel)> _continentDefaults
        = new()
        {
            ["Africa"] = (1, 20, 3.5),
            ["Antarctica"] = (-82, 0, 3),
            ["Asia"] = (34, 100, 3.5),
            ["Australia"] = (-25, 133, 4),
            ["Central/South America"] = (-15, -60, 4.6),
            ["Europe"] = (54, 15, 4.5),
            ["North America/Caribbean"] = (40, -100, 4.4)
        };

    private void GetContinentDefaults(string? continent, out double latitude, out double longitude, out double zoomLevel)
    {
        if (!string.IsNullOrWhiteSpace(continent) && _continentDefaults.TryGetValue(continent, out var value))
        {
            latitude = value.Latitude;
            longitude = value.Longitude;
            zoomLevel = value.ZoomLevel;
            return;
        }

        latitude = 20;
        longitude = 0;
        zoomLevel = 4;
    }

    #endregion

    #region Fields / state
    // ---------------------------------------------------------

    private bool _isInitializingCombos;
    private bool _isApplyingItem;
    private bool _mapFallbackActive;
    private bool _mapEditedByUser;

    #endregion

    #region small Helpers

    [System.Diagnostics.Conditional("DEBUG")]
    private void LogDebug(string message)
    {
        System.Diagnostics.Debug.WriteLine(message);
    }

    [System.Diagnostics.Conditional("DEBUG")]
    private void LogGuard(string source, string reason)
    {
        System.Diagnostics.Debug.WriteLine($"{source}: skip ({reason})");
    }

    #endregion

    #region ctor / loaded
    // ---------------------------------------------------------
    public Tbl87GeographicViewModel? ViewModel => DataContext as Tbl87GeographicViewModel;
    // ---------------------------------------------------------
    // CONSTRUCTOR
    // ---------------------------------------------------------
    public Tbl87GeographicEditControl()
    {
        InitializeComponent();
        Loaded += (_, _) => SynchronizeSelections();
    }

    public bool IsSpeciesSelectionEnabled
    {
        get => (bool)GetValue(IsSpeciesSelectionEnabledProperty);
        set => SetValue(IsSpeciesSelectionEnabledProperty, value);
    }

    public static readonly DependencyProperty IsSpeciesSelectionEnabledProperty =
        DependencyProperty.Register(nameof(IsSpeciesSelectionEnabled), typeof(bool),
            typeof(Tbl87GeographicEditControl), new PropertyMetadata(false));

    private void SpeciesCombo_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (!_isInitializingCombos && IsSpeciesSelectionEnabled && Item is { } item &&
            e.AddedItems.Count > 0 && e.AddedItems[0] is SpeciesChoice choice)
            item.SpeciesId = choice.SpeciesId;
    }

    #endregion

    private Tbl87GeographicMapWindow? _mapWindow;

    private void OpenMapButton_Click(object sender, RoutedEventArgs e)
    {
        if (Item is not { } item)
            return;

        if (_mapWindow != null)
        {
            _mapWindow.Activate();
            return;
        }
        LogDebug($"OpenMapButton_Click: id={item.GeographicId}, lat={item.Latitude}, lon={item.Longitude}, zoom={item.ZoomLevel}");
        _mapWindow = new Tbl87GeographicMapWindow(item);
        _mapWindow.MapStateCommitted += MapWindow_MapStateCommitted;
        _mapWindow.Closed += MapWindow_Closed;
        _mapWindow.Activate();
    }
    private void MapWindow_MapStateCommitted(object? sender, EventArgs e)
    {
        _mapEditedByUser = true;
        _mapFallbackActive = false;
    }

    private void MapWindow_Closed(object sender, WindowEventArgs args)
    {
        if (_mapWindow != null)
        {
            _mapWindow.MapStateCommitted -= MapWindow_MapStateCommitted;
            _mapWindow.Closed -= MapWindow_Closed;
            _mapWindow = null;
        }
    }

    private bool HasStoredPoints(Models.Tbl87Geographic? item)
    {
        if (item == null)
            return false;

        // Erst ab dem zweiten Punkt als "echte gespeicherte Punkte" behandeln
        return
            !(item.Latitude1 == 0 && item.Longitude1 == 0) ||
            !(item.Latitude2 == 0 && item.Longitude2 == 0) ||
            !(item.Latitude3 == 0 && item.Longitude3 == 0);
    }

    private Control? GetNextInputFocus()
    {
        if (Item == null)
            return InfoBox; // oder null, je nachdem was du willst

        // Priorität:
        // 1. Info muss gefüllt sein
        // 2. wenn Land noch fehlt -> CountryCombo
        // 3. sonst ContinentCombo
        // 4. sonst Info (Fallback)
        if (string.IsNullOrWhiteSpace(Item.Info))
            return InfoBox;

        if (string.IsNullOrWhiteSpace(Item.Country))
            return CountryCombo;

        if (string.IsNullOrWhiteSpace(Item.Continent))
            return ContinentCombo;

        return CountryCombo; // meist die präzisere Eingabe
    }

    private void FocusNextInput()
    {
        var next = GetNextInputFocus();
        next?.Focus(FocusState.Programmatic);
    }

    private void CountryCombo_OnSelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (_isInitializingCombos)
        {
            LogGuard(nameof(CountryCombo_OnSelectionChanged), "initializing");
            return;
        }

        if (_isApplyingItem)
        {
            LogGuard(nameof(CountryCombo_OnSelectionChanged), "applying item");
            return;
        }

        if (ViewModel == null || Item == null)
        {
            LogGuard(nameof(CountryCombo_OnSelectionChanged), "view model or item is null");
            return;
        }

        var country = (sender as ComboBox)?.SelectedItem as Models.TblCountry;
        if (country == null)
        {
            LogGuard(nameof(CountryCombo_OnSelectionChanged), "selected country is null");
            return;
        }

        if (string.Equals(Item.Country, country.Name, StringComparison.OrdinalIgnoreCase))
        {
            if (string.IsNullOrWhiteSpace(Item.Continent))
                ApplyContinentFromCountry(country);
            LogGuard(nameof(CountryCombo_OnSelectionChanged), "country already matches item");
            return;
        }

        // Country und Erdteil immer setzen, unabhängig von Karte und Punkten
        Item.Country = country.Name;
        ApplyContinentFromCountry(country, countryChanged: true);

        // Ab hier nur die Karten-Defaults
        if (HasStoredPoints(Item))
        {
            LogGuard(nameof(CountryCombo_OnSelectionChanged), "stored points already exist");
            return;
        }

        if (_mapEditedByUser)
        {
            LogGuard(nameof(CountryCombo_OnSelectionChanged), "map already edited by user");
            return;
        }

        // Country ist präziser als Continent und darf Fallback überschreiben
        Item.Latitude = country.Latitude;
        Item.Longitude = country.Longitude;

        Item.ZoomLevel = country.ZoomLevel.HasValue && country.ZoomLevel.Value > 0
            ? country.ZoomLevel.Value
            : 5;

        _mapFallbackActive = true;
    }

    private void ApplyContinentFromCountry(Models.TblCountry country, bool countryChanged = false)
    {
        var continents = ContinentLookup.Split(country.Continent);
        if (continents.Distinct(StringComparer.OrdinalIgnoreCase).Count() > 1)
        {
            if (countryChanged)
                Item!.Continent = null;
        }
        else if (continents.Length > 0
                 && !continents.Contains(Item!.Continent, StringComparer.OrdinalIgnoreCase))
        {
            Item.Continent = continents[0];
        }
        ContinentCombo.SelectedItem = Item!.Continent;
        UpdateContinentHint(country);
    }

    private void UpdateContinentHint(Models.TblCountry? country)
    {
        var continents = ContinentLookup.Split(country?.Continent)
            .Distinct(StringComparer.OrdinalIgnoreCase).ToArray();
        if (Item != null && string.IsNullOrWhiteSpace(Item.Continent) && continents.Length > 1)
        {
            ContinentHint.Text = $"{Localizer.Get().GetLocalizedString("Geographic_ChooseContinent")}: {string.Join("; ", continents)}";
            ToolTipService.SetToolTip(ContinentCombo, ContinentHint.Text);
            ContinentHint.Visibility = Visibility.Visible;
        }
        else
        {
            ContinentHint.Text = string.Empty;
            ToolTipService.SetToolTip(ContinentCombo, null);
            ContinentHint.Visibility = Visibility.Collapsed;
        }
    }

    private void ContinentCombo_OnSelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (_isInitializingCombos)
        {
            LogGuard(nameof(ContinentCombo_OnSelectionChanged), "initializing");
            return;
        }

        if (_isApplyingItem)
        {
            LogGuard(nameof(ContinentCombo_OnSelectionChanged), "applying item");
            return;
        }

        if (ViewModel == null || Item == null)
        {
            LogGuard(nameof(ContinentCombo_OnSelectionChanged), "view model or item is null");
            return;
        }

        var continent = (sender as ComboBox)?.SelectedItem as string;
        if (string.IsNullOrWhiteSpace(continent) ||
            string.Equals(Item.Continent, continent, StringComparison.OrdinalIgnoreCase))
            return;

        Item.Continent = continent;
        UpdateContinentHint(CountryCombo.SelectedItem as Models.TblCountry);

        if (HasStoredPoints(Item))
        {
            LogGuard(nameof(ContinentCombo_OnSelectionChanged), "stored points already exist");
            return;
        }

        if (_mapEditedByUser)
        {
            LogGuard(nameof(ContinentCombo_OnSelectionChanged), "map already edited by user");
            return;
        }

        // Nur grober Fallback
        GetContinentDefaults(continent, out var latitude, out var longitude, out var zoomLevel);


        // Continent nur anwenden, wenn noch kein Country gewählt ist
        if (string.IsNullOrWhiteSpace(Item.Country))
        {
            Item.Latitude = latitude;
            Item.Longitude = longitude;

            if (Item.ZoomLevel <= 0 || _mapFallbackActive)
                Item.ZoomLevel = zoomLevel;

            _mapFallbackActive = true;
        }
    }


    #region DEPENDENCY PROPERTY: ITEM
    // ---------------------------------------------------------
    public Models.Tbl87Geographic? Item
    {
        get => (Models.Tbl87Geographic?)GetValue(ItemProperty);
        set => SetValue(ItemProperty, value);
    }

    public static readonly DependencyProperty ItemProperty =
        DependencyProperty.Register(
            nameof(Item),
            typeof(Models.Tbl87Geographic),
            typeof(Tbl87GeographicEditControl),
            new PropertyMetadata(null, OnItemChanged));

    private static void OnItemChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        var control = (Tbl87GeographicEditControl)d;
        var item = e.NewValue as Models.Tbl87Geographic;

        control.LogDebug(
            $"OnItemChanged: oldId={(e.OldValue as Models.Tbl87Geographic)?.GeographicId}, newId={item?.GeographicId}");

        control.ApplyItem(item);
    }
    #endregion

    #region APPLY ITEM
    // ---------------------------------------------------------
    //
    private void ResetMapFallbackFlags()
    {
        _mapFallbackActive = false;
        _mapEditedByUser = false;
    }
    private void SynchronizeSelections()
    {
        _isInitializingCombos = true;
        try
        {
            SpeciesCombo.SelectedItem = ViewModel?.SpeciesChoices.FirstOrDefault(x => x.SpeciesId == Item?.SpeciesId);
            CountryCombo.SelectedItem = ViewModel?.CountryList.FirstOrDefault(x =>
                !string.IsNullOrWhiteSpace(Item?.Country) &&
                string.Equals(x.Name, Item.Country, StringComparison.OrdinalIgnoreCase));
            ContinentCombo.SelectedItem = Item?.Continent;
            UpdateContinentHint(CountryCombo.SelectedItem as Models.TblCountry);
        }
        finally
        {
            _isInitializingCombos = false;
        }
    }

    private void ApplyItem(Models.Tbl87Geographic? newItem)
    {
        LogDebug($"ApplyItem: itemId={newItem?.GeographicId}");
        LogDebug($"ApplyItem values: id={newItem?.GeographicId}, lat={newItem?.Latitude}, lon={newItem?.Longitude}, zoom={newItem?.ZoomLevel}, country={newItem?.Country}, continent={newItem?.Continent}");

        SynchronizeSelections();
        DispatcherQueue.TryEnqueue(Microsoft.UI.Dispatching.DispatcherQueuePriority.Low, () =>
        {
            if (IsLoaded && ReferenceEquals(Item, newItem))
                SynchronizeSelections();
        });

        if (newItem == null)
        {
            ResetMapFallbackFlags();
            LogGuard(nameof(ApplyItem), "newItem is null");
            return;
        }

        if (newItem.GeographicId == 0)
        {
            ResetMapFallbackFlags();
        }

        _isApplyingItem = true;
        _isInitializingCombos = true;

        try
        {
            // aktuell keine Map-Logik mehr im EditControl
        }
        finally
        {
            _isInitializingCombos = false;
            _isApplyingItem = false;
        }

        // Fokus nur bei neuem Datensatz, nicht beim Blättern in der Liste
        if (newItem.GeographicId == 0)
        {
            DispatcherQueue.TryEnqueue(FocusNextInput);
        }
    }
    #endregion

    #region VALIDATION HELPER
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
    #endregion

    #region VALID YEAR VALIDATION
    // ---------------------------------------------------------                   
    //private void ValidYearBox_OnTextChanged(object sender, TextChangedEventArgs e)
    //{
    //    UpdateValidationState(ValidYearBox, Item?.HasValidYearError ?? false);
    //}

    //private void ValidYearBox_OnLoaded(object sender, RoutedEventArgs e)
    //{
    //    UpdateValidationState(ValidYearBox, Item?.HasValidYearError ?? false);
    //}
    #endregion

    #region AUTHOR YEAR VALIDATION
    // ---------------------------------------------------------                   

    private void AuthorYearBox_OnTextChanged(object sender, TextChangedEventArgs e)
    {
        UpdateValidationState(AuthorYearBox, Item?.HasAuthorYearError ?? false);
    }

    private void AuthorYearBox_OnLoaded(object sender, RoutedEventArgs e)
    {
        UpdateValidationState(AuthorYearBox, Item?.HasAuthorYearError ?? false);
    }
    #endregion


    // ---------------------------------------------------------
    //  Info
    // ---------------------------------------------------------

    private void InfoBox_OnLoaded(object sender, RoutedEventArgs e)
        => UpdateValidationState(InfoBox, Item?.HasInfoError ?? false);

    private void InfoBox_OnTextChanged(object sender, TextChangedEventArgs e)
        => UpdateValidationState(InfoBox, Item?.HasInfoError ?? false);

    #region HTTP VALIDATION
    // ---------------------------------------------------------                   

    private void HttpBox_OnTextChanged(object sender, TextChangedEventArgs e)
    {
        UpdateValidationState(HttpBox, Item?.HasHttpError ?? false);
    }

    private void HttpBox_OnLoaded(object sender, RoutedEventArgs e)
    {
        UpdateValidationState(HttpBox, Item?.HasHttpError ?? false);
    }
    #endregion

}
