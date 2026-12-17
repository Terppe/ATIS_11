using System.Configuration;
using System.Reflection;
using System.Text.Json;
using ATIS.Helpers;
using ATIS.Interfaces;
using ATIS.Models;
using ATIS.Views.Admin;
using ATIS.Views.Auth;
using ATIS.Views.Modules.Tbl03Regnum;
using ATIS.Views.Modules.Tbl06Phylum;
using ATIS.Views.Modules.Tbl12Subphylum;
using ATIS.Views.Modules.Tbl18Superclass;
using ATIS.Views.Modules.Tbl21Class;
using ATIS.Views.Modules.Tbl24Subclass;
using ATIS.Views.Modules.Tbl27Infraclass;
using ATIS.Views.Modules.Tbl30Legio;
using ATIS.Views.Modules.Tbl33Ordo;
using ATIS.Views.Modules.Tbl36Subordo;
using ATIS.Views.Modules.Tbl39Infraordo;
using ATIS.Views.Modules.Tbl42Superfamily;
using ATIS.Views.Modules.Tbl45Family;
using ATIS.Views.Modules.Tbl48Subfamily;
using ATIS.Views.Modules.Tbl51Infrafamily;
using ATIS.Views.Modules.Tbl54Supertribus;
using ATIS.Views.Modules.Tbl57Tribus;
using ATIS.Views.Modules.Tbl60Subtribus;
using ATIS.Views.Modules.Tbl63Infratribus;
using ATIS.Views.Modules.Tbl66Genus;
using ATIS.Views.Modules.Tbl68Speciesgroup;
using ATIS.Views.Modules.Tbl75Species;
using ATIS.Views.Modules.Tbl78Name;
using ATIS.Views.Modules.Tbl81Image;
using ATIS.Views.Modules.Tbl84Synonym;
using ATIS.Views.Modules.Tbl87Geographic;
using ATIS.Views.Modules.Tbl90RefAuthor;
using ATIS.Views.Modules.Tbl90Reference;
using ATIS.Views.Modules.Tbl90RefExpert;
using ATIS.Views.Modules.Tbl90RefSource;
using ATIS.Views.Modules.Tbl93Comment;
using ATIS.Views.Modules.TblCountry;
using ATIS.Views.Modules.TblDisease;
using ATIS.Views.Modules.TblFood;
using ATIS.Views.Modules.TblMiscellaneous;
using ATIS.Views.Modules.TblUserProfile;
using ATIS.Views.Search;
using ATIS.Views.Settings;
using ATIS.Views.User;
using CommunityToolkit.Mvvm.DependencyInjection;
using Microsoft.UI;
using Microsoft.UI.Windowing;
using Microsoft.UI.Xaml.Media;
using WinRT.Interop;
using WinUI3Localizer;

namespace ATIS.Views.Main;

public sealed partial class MainPage : Page
{
    public MainViewModel ViewModel { get; set; }
    private string _currentPageTag { get; set; }
    private IDialogService dialog;
    private readonly HashSet<Page> _cachedEditingPages = new();
    public bool HasCachedEditingPages => _cachedEditingPages.Count > 0;
    public string? WinAppSdkVersion { get; set; } = ConfigurationManager.AppSettings.Get("WinAppSDK");

    public MainPage()
    {
        ViewModel = App.GetService<MainViewModel>();
        dialog = App.GetService<IDialogService>();

        InitializeComponent();
        NavFrame.Navigating += NavFrame_Navigating;
        UpdateUserAreaVisibility();

        NavFrame.Navigate(typeof(HomePage)); // ← garantiert sofort sichtbar

        _currentPageTag = "ATIS.Views.Main.HomePage";

        NavView.SelectedItem = NavView.MenuItems
            .OfType<NavigationViewItem>()
            .First(i => (string)i.Tag == _currentPageTag);

        // Cursor im NavigationView setzen
        var homeItem = NavView.MenuItems
            .OfType<NavigationViewItem>()
            .FirstOrDefault(i => (string)i.Tag == "ATIS.Views.Main.HomePage");
        if (homeItem != null)
            NavView.SelectedItem = homeItem;

        Loaded += OnLoaded;
    }

    private async void OnLoaded(object sender, RoutedEventArgs e)
    {
        App.MainWindow?.ExtendsContentIntoTitleBar = true;
        App.MainWindow?.SetTitleBar(AppTitleBar);

        await ViewModel.InitAsync();

        //Version
        TbVersion.Text = BuildInfo.Text;
    }

    private static bool IsPublicPage(Type pageType)
    {
        return pageType == typeof(HomePage) ||
               pageType == typeof(SearchPage) ||
               pageType.Namespace ==
               typeof(ATIS.Views.Search.DetailPages.TblDiseaseDetailPage).Namespace;
    }

    private async void NavFrame_Navigating(
        object sender, NavigatingCancelEventArgs e)
    {
        if (CanOpenPage(e.SourcePageType))
            return;

        e.Cancel = true;

        await dialog.ShowErrorAsync(
            "Error_NoPermission_Title",
            "Error_NoPermission_Message");
    }
    private void UpdateUserAreaVisibility()
    {
        NavUser_Area.Visibility =
            App.GetService<IUserService>().IsAuthenticated
                ? Visibility.Visible
                : Visibility.Collapsed;

        NavAdmin_Area.Visibility =
            Permission.HasAccess("Administrator")
                ? Visibility.Visible
                : Visibility.Collapsed;

        NavView.IsSettingsVisible = Permission.HasAccess("Administrator");

        ControlsSearchBox.ItemsSource = null;
    }

    private void AppTitleBar_OnBackRequested(Microsoft.UI.Xaml.Controls.TitleBar sender, object args)
    {
        if (NavFrame.CanGoBack)
        {
            NavFrame.GoBack();
        }
    }

    private void AppTitleBar_OnPaneToggleRequested(Microsoft.UI.Xaml.Controls.TitleBar sender, object args)
    {
        NavView.IsPaneOpen = !NavView.IsPaneOpen;
    }

    private void AutoSuggestBox_QuerySubmitted(AutoSuggestBox sender, AutoSuggestBoxQuerySubmittedEventArgs args)
    {
        NavFrame.Navigate(typeof(SearchPage), args.QueryText);
    }

    private void NavFrame_Navigated(object sender, NavigationEventArgs e)
    {
        AppTitleBar.IsBackButtonVisible = NavFrame.CanGoBack;

        if (e.Content is Page page && page.NavigationCacheMode != NavigationCacheMode.Disabled)
            _cachedEditingPages.Add(page);

        if (e.SourcePageType == typeof(SearchPage))
        {
            _currentPageTag = typeof(SearchPage).FullName!;
            NavView.SelectedItem = NavSearch;
        }
    }

    private void SearchSearchBox_OnLoaded(object sender, RoutedEventArgs e)
    {
        SearchSearchBox.Visibility = Visibility.Visible;
        SearchSearchBox.Focus(FocusState.Programmatic);
        SearchSearchBox.PlaceholderText = "SearchName";
    }

    private async void MenuFlyoutItem_Click(object sender, RoutedEventArgs e)
    {
        if (sender is MenuFlyoutItem selectedItem)
        {
            var sortOption = selectedItem.Tag.ToString();
            switch (sortOption)
            {
                case "login":
                    await LogIn();
                    break;
                case "register":
                    await Register();
                    break;
                case "changepw":
                    await ChangePassword();
                    break;
                case "forgotpw":
                    await ForgotPassword();
                    break;
                case "update":
                    await CheckForUpdatesAsync();
                    break;
                case "logout":
                    await LogOut();
                    break;
                case "showlogfile":
                    SimpleLog.ShowLogFile();
                    break;
                case "close":
                    _ = App.RequestCloseAsync();
                    break;
            }
        }
    }


    //--------------------------------------------------------------------
    private async void MenuFlyoutLanguage_Click(object sender, RoutedEventArgs e)
    {
        if (sender is MenuFlyoutItem item && item.Tag is string languageCode)
        {
            await ReloadLanguage(languageCode);
        }
    }
    private async Task ReloadLanguage(string languageOverride)
    {
        if (!await App.SetCultureAsync(languageOverride))
            return;
        App.RaiseLanguageChanged(languageOverride); // alle VMs informieren

        // 3. UI neu laden color in header
        ChangeLanguageLoginReset();
    }
    private void ChangeLanguageLoginReset()
    {
        var name = App.GetService<IUserService>().CurrentUser;
        if (!string.IsNullOrWhiteSpace(name))
        {
            TbUser.Foreground = new SolidColorBrush(Colors.Green);
            TbUser.Text = name + " " + Localizer.Get().GetLocalizedString("LoggedIn");
        }
        else
        {
            SetLoggedOutStatus();
        }
    }
    //----------------------------------------------------

    private async void MenuFlyoutTheme_Click(object sender, RoutedEventArgs e)
    {
        if (sender is not MenuFlyoutItem { Tag: string theme })
            return;

        try
        {
            App.SaveTheme(theme);
        }
        catch (Nucs.JsonSettings.JsonSettingsException ex)
        {
            SimpleLog.Error($"App-Design konnte nicht gespeichert werden: {ex.Message}");

            await new ContentDialog
            {
                XamlRoot = this.XamlRoot,
                Title = "App-Design",
                Content = "Das Design konnte nicht gespeichert werden. Bitte prüfen Sie den Zugriff auf settings.json.",
                CloseButtonText = "OK"
            }.ShowAsync();
        }
    }
    //----------------------------------------------------

    private async Task LogIn()
    {
        var loc = Localizer.Get();

        var loginView = new LoginView();
        var dialog = new ContentDialog
        {
            XamlRoot = XamlRoot,
            Title = loc.GetLocalizedString("Login"),
            RequestedTheme = App.MainRoot!.ActualTheme,
            Content = loginView,
            CloseButtonText = loc.GetLocalizedString("Close")
        };

        loginView.ViewModel.LoginSucceeded += (_, _) =>
        {
            if (NavFrame.Content is UserAreaPage userArea)
                userArea.ViewModel.ResetProfile();
            UpdateUserAreaVisibility();
            dialog.Hide();
        };
        await dialog.ShowAsync();

        EnforceCurrentPagePermission();

        if (NavFrame.Content is UserAreaPage userAreaPage)
            await userAreaPage.ViewModel.LoadAsync();

        var userService = App.GetService<IUserService>();
        if (!string.IsNullOrWhiteSpace(userService.CurrentUser))
        {
            TbUser.Foreground = new SolidColorBrush(Colors.Green);
            TbUser.Text = userService.CurrentUser + " " + loc.GetLocalizedString("Status_Login_User_Successful");
        }
        else
        {
            SetLoggedOutStatus();
        }
    }
    private async Task Register()
    {
        var loc = Localizer.Get();

        var registerView = new RegisterView();
        var dialog = new ContentDialog
        {
            XamlRoot = XamlRoot,
            Title = loc.GetLocalizedString("Register"),
            RequestedTheme = App.MainRoot!.ActualTheme,
            Content = registerView,
            CloseButtonText = loc.GetLocalizedString("Close")
        };

        registerView.ViewModel.RegisterSucceeded += (_, _) => dialog.Hide();

        await dialog.ShowAsync();
    }

    private async Task ForgotPassword()
    {
        var loc = Localizer.Get();

        var view = new ForgotPasswordView();
        var dialog = new ContentDialog
        {
            XamlRoot = XamlRoot,
            RequestedTheme = App.MainRoot!.ActualTheme,
            Title = loc.GetLocalizedString("ForgotPassword"),
            Content = view,
            CloseButtonText = loc.GetLocalizedString("Close")
        };

        await dialog.ShowAsync();
    }

    private async Task ChangePassword()
    {
        var loc = Localizer.Get();

        var view = new ChangePasswordView();
        var dialog = new ContentDialog
        {
            XamlRoot = XamlRoot,
            Title = loc.GetLocalizedString("ChangePassword"),
            RequestedTheme = App.MainRoot!.ActualTheme,
            Content = view,
            CloseButtonText = loc.GetLocalizedString("Close")
        };

        view.ViewModel.PasswordChangedSucceeded += (_, _) => dialog.Hide();

        await dialog.ShowAsync();
    }

    private static readonly HttpClient UpdateHttpClient = new()
    {
        Timeout = TimeSpan.FromSeconds(15)
    };

    public async Task CheckForUpdatesAsync(bool showStatusMessages = true)
    {
        var loc = Localizer.Get();
        if (XamlRoot == null)
        {
            var loaded = new TaskCompletionSource();
            void OnLoaded(object s, RoutedEventArgs e)
            {
                Loaded -= OnLoaded;
                loaded.TrySetResult();
            }

            Loaded += OnLoaded;
            await loaded.Task;
        }

        async Task ShowMessageAsync(string title, string message)
        {
            if (!showStatusMessages)
            {
                SimpleLog.Error($"{title}: {message}");
                return;
            }

            try
            {
                var dialog = new ContentDialog
                {
                    XamlRoot = XamlRoot,
                    RequestedTheme = App.MainRoot!.ActualTheme,
                    Title = title,
                    Content = message,
                    CloseButtonText = loc.GetLocalizedString("Close")
                };

                await dialog.ShowAsync();
            }
            catch (InvalidOperationException ex)
            {
                SimpleLog.Error($"Dialog nicht anzeigbar: {ex.Message}");
            }
        }

        try
        {
            using var request = new HttpRequestMessage(
                HttpMethod.Get,
                "https://api.github.com/repos/Terppe/ATIS_11/releases/latest");
            request.Headers.UserAgent.ParseAdd("ATIS-Update-Check");

            using var response = await UpdateHttpClient.SendAsync(request);
            response.EnsureSuccessStatusCode();

            using var document = JsonDocument.Parse(
                await response.Content.ReadAsStringAsync());

            var root = document.RootElement;
            var tag = root.GetProperty("tag_name").GetString();
            var releaseUrlText = root.GetProperty("html_url").GetString();

            if (string.IsNullOrWhiteSpace(tag) ||
                !Uri.TryCreate(releaseUrlText, UriKind.Absolute, out var releaseUrl) ||
                releaseUrl.Scheme != Uri.UriSchemeHttps)
            {
                throw new InvalidDataException("GitHub hat ungültige Release-Daten geliefert.");
            }

            var currentInfo = typeof(App).Assembly
                .GetCustomAttribute<AssemblyInformationalVersionAttribute>()
                ?.InformationalVersion ?? "0.0.0";

            var latestText = tag.TrimStart('v', 'V').Split('-', '+')[0];
            var currentText = currentInfo.Split('-', '+')[0];

            if (!Version.TryParse(latestText, out var latestVersion) ||
                !Version.TryParse(currentText, out var currentVersion))
            {
                throw new InvalidDataException("Die App- oder Release-Version ist ungültig.");
            }

            if (latestVersion <= currentVersion)
            {
                await ShowMessageAsync("Kein Update verfügbar", $"Installiert ist bereits ATIS {currentInfo}.");
                return;
            }

            var updateDialog = new ContentDialog
            {
                XamlRoot = XamlRoot,
                Title = loc.GetLocalizedString("Update_Available"),
                RequestedTheme = App.MainRoot!.ActualTheme,
                Content = $"{loc.GetLocalizedString("New_Version")}: {tag}",
                PrimaryButtonText = loc.GetLocalizedString("Open_Release"),
                CloseButtonText = loc.GetLocalizedString("Later")
            };

            try
            {
                if (await updateDialog.ShowAsync() == ContentDialogResult.Primary)
                {
                    await Windows.System.Launcher.LaunchUriAsync(releaseUrl);
                }
            }
            catch (InvalidOperationException ex)
            {
                SimpleLog.Error($"Update-Dialog nicht anzeigbar: {ex.Message}");
            }
        }
        catch (Exception ex) when (
            ex is HttpRequestException or TaskCanceledException or JsonException or
            KeyNotFoundException or InvalidDataException or InvalidOperationException)
        {
            await ShowMessageAsync("Updateprüfung fehlgeschlagen", ex.Message);
        }
    }
    private async Task LogOut()
    {
        var messageKey = HasCachedEditingPages
            ? "Confirm_Logout_Unsaved_Message"
            : "Confirm_Logout_Message";
        if (!await dialog.ShowYesNoAsync("Confirm_Logout_Title", messageKey))
            return;

        var userArea = NavFrame.Content as UserAreaPage;
        if (_cachedEditingPages.Count > 0)
        {
            if (!NavFrame.Navigate(typeof(HomePage)))
                return;

            _currentPageTag = typeof(HomePage).FullName!;
            NavView.SelectedItem = NavHome;

            foreach (var page in _cachedEditingPages)
                page.NavigationCacheMode = NavigationCacheMode.Disabled;

            _cachedEditingPages.Clear();
            NavFrame.BackStack.Clear();
            NavFrame.ForwardStack.Clear();
            AppTitleBar.IsBackButtonVisible = false;
        }

        App.GetService<IUserService>().Clear();
        userArea?.ViewModel.ResetProfile();

        UpdateUserAreaVisibility();
        EnforceCurrentPagePermission();

        SetLoggedOutStatus();
    }

    private void SetLoggedOutStatus()
    {
        TbUser.Foreground = new SolidColorBrush(Colors.Red);
        TbUser.Text = Localizer.Get().GetLocalizedString("Status_No_User_Logged_In");
    }

    private void ControlsSearchBox_QuerySubmitted(AutoSuggestBox sender, AutoSuggestBoxQuerySubmittedEventArgs args)
    {
        // User selected an item from the suggestion list, take an action on it here.

        if (args.ChosenSuggestion == null)
        {
            return;
        }

        if ((string)args.ChosenSuggestion == (string)NavHome.Content)
        {
            NavFrame.Navigate(typeof(HomePage));
            return;
        }

        if ((string)args.ChosenSuggestion == (string)NavSearch.Content)
        {
            NavFrame.Navigate(typeof(SearchPage));
            return;
        }

        if ((string)args.ChosenSuggestion == (string)NavSpecies.Content)
        {
            NavFrame.Navigate(typeof(Tbl75SpeciesPage));
            return;
        }

        if ((string)args.ChosenSuggestion == (string)NavGenus.Content)
        {
            NavFrame.Navigate(typeof(Tbl66GenusPage));
            return;
        }

        if ((string)args.ChosenSuggestion == (string)NavSpeciesgroup.Content)
        {
            NavFrame.Navigate(typeof(Tbl68SpeciesgroupPage));
            return;
        }

        //-------------------------------------------
        if ((string)args.ChosenSuggestion == (string)NavInfratribus.Content)
        {
            NavFrame.Navigate(typeof(Tbl63InfratribusPage));
        }

        if ((string)args.ChosenSuggestion == (string)NavSubtribus.Content)
        {
            NavFrame.Navigate(typeof(Tbl60SubtribusPage));
        }

        if ((string)args.ChosenSuggestion == (string)NavTribus.Content)
        {
            NavFrame.Navigate(typeof(Tbl57TribusPage));
        }

        if ((string)args.ChosenSuggestion == (string)NavSupertribus.Content)
        {
            NavFrame.Navigate(typeof(Tbl54SupertribusPage));
        }

        //-------------------------------------------
        if ((string)args.ChosenSuggestion == (string)NavInfrafamily.Content)
        {
            NavFrame.Navigate(typeof(Tbl51InfrafamilyPage));
        }

        if ((string)args.ChosenSuggestion == (string)NavSubfamily.Content)
        {
            NavFrame.Navigate(typeof(Tbl48SubfamilyPage));
        }

        if ((string)args.ChosenSuggestion == (string)NavFamily.Content)
        {
            NavFrame.Navigate(typeof(Tbl45FamilyPage));
        }

        if ((string)args.ChosenSuggestion == (string)NavSuperfamily.Content)
        {
            NavFrame.Navigate(typeof(Tbl42SuperfamilyPage));
        }
        //-------------------------------------------

        if ((string)args.ChosenSuggestion == (string)NavInfrafamily.Content)
        {
            NavFrame.Navigate(typeof(Tbl51InfrafamilyPage));
        }

        if ((string)args.ChosenSuggestion == (string)NavSubfamily.Content)
        {
            NavFrame.Navigate(typeof(Tbl48SubfamilyPage));
        }

        if ((string)args.ChosenSuggestion == (string)NavFamily.Content)
        {
            NavFrame.Navigate(typeof(Tbl45FamilyPage));
        }

        if ((string)args.ChosenSuggestion == (string)NavSuperfamily.Content)
        {
            NavFrame.Navigate(typeof(Tbl42SuperfamilyPage));
        }

        //----------------------------------------
        if ((string)args.ChosenSuggestion == (string)NavInfraordo.Content)
        {
            NavFrame.Navigate(typeof(Tbl39InfraordoPage));
        }

        if ((string)args.ChosenSuggestion == (string)NavSubordo.Content)
        {
            NavFrame.Navigate(typeof(Tbl36SubordoPage));
        }

        if ((string)args.ChosenSuggestion == (string)NavOrdo.Content)
        {
            NavFrame.Navigate(typeof(Tbl33OrdoPage));
        }

        if ((string)args.ChosenSuggestion == (string)NavLegio.Content)
        {
            NavFrame.Navigate(typeof(Tbl30LegioPage));
        }

        //--------------------------------------------
        if ((string)args.ChosenSuggestion == (string)NavInfraclass.Content)
        {
            NavFrame.Navigate(typeof(Tbl27InfraclassPage));
        }

        if ((string)args.ChosenSuggestion == (string)NavSubclass.Content)
        {
            NavFrame.Navigate(typeof(Tbl24SubclassPage));
        }

        if ((string)args.ChosenSuggestion == (string)NavClass.Content)
        {
            NavFrame.Navigate(typeof(Tbl21ClassPage));
        }

        if ((string)args.ChosenSuggestion == (string)NavSuperclass.Content)
        {
            NavFrame.Navigate(typeof(Tbl18SuperclassPage));
        }

        //-------------------------------------------
        if ((string)args.ChosenSuggestion == (string)NavSubphylum.Content)
        {
            NavFrame.Navigate(typeof(Tbl12SubphylumPage));
        }

        if ((string)args.ChosenSuggestion == (string)NavPhylum.Content)
        {
            NavFrame.Navigate(typeof(Tbl06PhylumPage));
        }

        //---------------------------------------------
        if ((string)args.ChosenSuggestion == (string)NavRegnum.Content)
        {
            NavFrame.Navigate(typeof(Tbl03RegnumPage));
        }

        //---------------------------------------------
        if ((string)args.ChosenSuggestion == (string)NavNames.Content)
        {
            NavFrame.Navigate(typeof(Tbl78NamePage));
        }

        if ((string)args.ChosenSuggestion == (string)NavImages.Content)
        {
            NavFrame.Navigate(typeof(Tbl81ImagePage));
        }

        if ((string)args.ChosenSuggestion == (string)NavSynonyms.Content)
        {
            NavFrame.Navigate(typeof(Tbl84SynonymPage));
        }

        if ((string)args.ChosenSuggestion == (string)NavGeographics.Content)
        {
            NavFrame.Navigate(typeof(Tbl87GeographicPage));
        }

        if ((string)args.ChosenSuggestion == (string)NavReferences.Content)
        {
           NavFrame.Navigate(typeof(Tbl90ReferencePage));
        }

        //------------------------------------------
        if ((string)args.ChosenSuggestion == (string)NavRefAuthors.Content)
        {
            NavFrame.Navigate(typeof(Tbl90RefAuthorPage));
        }

        if ((string)args.ChosenSuggestion == (string)NavRefExperts.Content)
        {
            NavFrame.Navigate(typeof(Tbl90RefExpertPage));
        }

        if ((string)args.ChosenSuggestion == (string)NavRefSources.Content)
        {
            NavFrame.Navigate(typeof(Tbl90RefSourcePage));
        }

        if ((string)args.ChosenSuggestion == (string)NavComments.Content)
        {
            NavFrame.Navigate(typeof(Tbl93CommentPage));
        }

        //-----------------------------------------------

        if ((string)args.ChosenSuggestion == (string)NavCountries.Content)
        {
            NavFrame.Navigate(typeof(TblCountryPage));
        }

        if ((string)args.ChosenSuggestion == (string)NavUserProfiles.Content)
        {
            NavFrame.Navigate(typeof(TblUserProfilePage));
        }

        if ((string)args.ChosenSuggestion == (string)NavDiseases1.Content)
        {
            NavFrame.Navigate(typeof(TblDiseasePage));
        }

        if ((string)args.ChosenSuggestion == (string)NavFoods1.Content)
        {
            NavFrame.Navigate(typeof(TblFoodPage));
        }

        if ((string)args.ChosenSuggestion == (string)NavMiscellaneousses1.Content)
        {
            NavFrame.Navigate(typeof(TblMiscellaneousPage));
        }

        //--------------------------------------------

        if ((string)args.ChosenSuggestion == (string)NavAdmin_Area.Content)
        {
            NavFrame.Navigate(typeof(AdminAreaPage));
        }

        if ((string)args.ChosenSuggestion == (string)NavUser_Area.Content)
        {
            NavFrame.Navigate(typeof(UserAreaPage));
        }
    }

    #region [ PERMISSION ROLES ]

    // zentral: Tag -> erlaubte Rollen
    private static readonly Dictionary<string, string[]> PageRoleRules = new(StringComparer.OrdinalIgnoreCase)
    {
        // Beispiel: nur Admin + Developer
        ["ATIS.Views.Modules.Tbl75Species.Tbl75SpeciesPage"] = new[] { "Administrator", "Developer" },

        // weitere Ausnahmen...
        // ["ATIS.Views.Modules.XYZ.SomePage"] = new[] { "Administrator" },
    };

    // Standardrollen für alle Module-Seiten ohne Sonderregel
    private static readonly string[] DefaultModuleRoles =
    {
        "Administrator", "Developer", "Zoologist", "Biologist"
    };

    private static bool CanOpenPage(Type pageType)
    {
        if (pageType == typeof(AdminAreaPage) || pageType == typeof(SettingsPage))
            return Permission.HasAccess("Administrator");

        return IsPublicPage(pageType) ||
               App.GetService<IUserService>().IsAuthenticated;
    }

    private async void NavigationView_ItemInvoked(NavigationView sender, NavigationViewItemInvokedEventArgs args)
    {
        if (args.IsSettingsInvoked)
        {
            NavFrame.Navigate(typeof(SettingsPage), null, args.RecommendedNavigationTransitionInfo);
            return;
        }

        if (args.InvokedItemContainer?.Tag is not string tag || string.IsNullOrWhiteSpace(tag))
            return;

        var newPage = Type.GetType(tag);
        if (newPage is null) return;

        var isModulePage = tag.Contains(".Views.Modules.", StringComparison.OrdinalIgnoreCase);

        if (isModulePage)
        {
            // hat diese Seite eine Sonderregel?
            var allowedRoles = PageRoleRules.TryGetValue(tag, out var roles)
                ? roles
                : DefaultModuleRoles;

            if (!Permission.HasAccess(allowedRoles))
            {
                await dialog.ShowErrorAsync("Error_NoPermission_Title", "Error_NoPermission_Message");
                NavFrame.Navigate(typeof(HomePage));
                return;
            }
        }

        NavFrame.Navigate(newPage, null, args.RecommendedNavigationTransitionInfo);
    }

    private void EnforceCurrentPagePermission()
    {
        if (NavFrame.Content is not Page currentPage) return;

        var pageType = currentPage.GetType();

        if (!CanOpenPage(pageType))
        {
            NavFrame.Navigate(typeof(HomePage));
            return;
        }

        var fullName = pageType.FullName ?? string.Empty;

        var isModulePage = fullName.Contains(".Views.Modules.", StringComparison.OrdinalIgnoreCase);
        if (!isModulePage) return;

        var allowedRoles = PageRoleRules.TryGetValue(fullName, out var roles)
            ? roles
            : DefaultModuleRoles;

        if (!CanOpenPage(pageType))
        {
            NavFrame.Navigate(typeof(HomePage));
            return;
        }
    }
    private void NavigationView_Loaded(object sender, RoutedEventArgs e)
    {
        // NICHT navigieren!
        NavView.SelectedItem = NavHome;
    }
    #endregion
    private void ControlsSearchBox_TextChanged(AutoSuggestBox sender, AutoSuggestBoxTextChangedEventArgs args)
    {
        // Only get results when it was a user typing, 
        // otherwise assume the value got filled in by TextMemberPath 
        // or the handler for SuggestionChosen.
        if (args.Reason == AutoSuggestionBoxTextChangeReason.UserInput)
        {
            //Set the ItemsSource to be your filtered dataset
            //sender.ItemsSource = dataset;

            var searchText = sender.Text;

            var resultList = new List<string>();

            var itemlist = NavView.MenuItems.ToList();

            CheckItems(itemlist, resultList, searchText);

            sender.ItemsSource = resultList;
        }
    }

    public static List<string> CheckItems(List<object> sourceList, List<string> resultList, string searchText)
    {
        foreach (var item in sourceList)
        {
            if (item.GetType() == typeof(NavigationViewItem))
            {
                // get first level item
                var viewItem = item as NavigationViewItem;

                //check if contains second level items
                if (viewItem != null)
                {
                    var level2Items = viewItem.MenuItems.ToList();

                    if (level2Items.Count > 0)
                    {
                        CheckItems(level2Items, resultList, searchText);
                    }
                    else
                    {
                        // this is the first level item
                        var text = viewItem.Content?.ToString();
                        if (text != null && text.ToLowerInvariant().Contains(searchText))
                        {
                            resultList.Add(text);
                        }
                    }
                }
            }
        }

        return resultList;
    }

}
