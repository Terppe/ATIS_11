using System.Collections.ObjectModel;
using System.Runtime.InteropServices.WindowsRuntime;
using System.Windows.Input;
using ATIS.Interfaces;
using ATIS.Models;
using ATIS.Services;
using ATIS.Views.Base;
using ATIS.Views.Modules.Hierarchy;
using Microsoft.EntityFrameworkCore;
using Microsoft.UI.Xaml.Media.Imaging;
using Windows.Storage.Pickers;
using WinRT.Interop;
using WinUI3Localizer;

//    TblUserProfileViewModel Skriptdatum:   10.10.2026  10:32    

namespace ATIS.Views.Modules.TblUserProfile;

public class TblUserProfileViewModel : BaseBossListViewModel<Models.TblUserProfile>
{

    private readonly LookupService _lookupService;
    public ICommand SortCommand { get; }
    public IAsyncRelayCommand SelectProfileImageCommand { get; }
    public IRelayCommand RemoveProfileImageCommand { get; }

    private BitmapImage? _profileImage;
    public BitmapImage? ProfileImage
    {
        get => _profileImage;
        private set => SetProperty(ref _profileImage, value);
    }

    private int _currentParentId;
    private bool _wasEmptyBeforeSave;
    private Func<int, Task<IEnumerable<Models.TblUserProfile>>>? _activeLoader;
    private readonly Action<string> _langHandler;

    // ---------------------------------------------------------                   
    // CTOR
    // ---------------------------------------------------------                   
    public TblUserProfileViewModel(
        IDbContextFactory<AtisDbContext> factory,
        IDialogService dialog,
        HierarchyCoordinator coordinator,
        LookupService lookupService,
        IUserService user)
        : base(new DataService(factory, user), dialog, coordinator)
    {

        _lookupService = lookupService;

        SortCommand = new CommunityToolkit.Mvvm.Input.RelayCommand<string>(SortBy);
        SelectProfileImageCommand = new AsyncRelayCommand(SelectProfileImageAsync, () => SelectedItem != null);
        RemoveProfileImageCommand = new RelayCommand(RemoveProfileImage,
            () => SelectedItem?.Filestream is { Length: > 0 });

        RegisterHeader("Id", "Id");
        RegisterHeader("Name", "Name");

        _langHandler = _ => ApplyHeaders();
        App.LanguageChanged += _langHandler;

        ApplyHeaders();
    }

    public async Task LoadReferenceLookupsAsync()
    {
        //await UserProfileReferenceViewModel.LoadReferenceLookupsAsync();
    }


    // ---------------------------------------------------------
    // LOOKUPS
    // ---------------------------------------------------------
    public ObservableCollection<string> CountryNameList { get; private set; } = new();
    public ObservableCollection<Models.TblCountry> CountryList { get; private set; } = new();
    public Dictionary<int, string?> CountryLookup { get; private set; } = new();
    public async Task LoadCountryLookupAsync()
    {
        var list = await _lookupService.GetCountryListAsync();
        CountryList = new ObservableCollection<Models.TblCountry>(list);
        CountryLookup = list.ToDictionary(x => x.CountryId, x => x.Name);
        OnPropertyChanged(nameof(CountryLookup));
        OnPropertyChanged(nameof(CountryList));
    }
    // ---------------------------------------------------------                  
    // SORTING HEADERS
    // ---------------------------------------------------------    
    private void ApplyHeaders()
    {
        var loc = Localizer.Get();
        UpdateHeader("Id", string.IsNullOrWhiteSpace(loc.GetLocalizedString("HeaderSort_UserProfileId")) ? "Id" : loc.GetLocalizedString("HeaderSort_UserProfileId"));
        UpdateHeader("Name", string.IsNullOrWhiteSpace(loc.GetLocalizedString("HeaderSort_UserProfileName")) ? "Name" : loc.GetLocalizedString("HeaderSort_UserProfileName"));
    }

    public void Dispose()
    {
        App.LanguageChanged -= _langHandler;
    }

    // ---------------------------------------------------------               
    // UI STATE
    // ---------------------------------------------------------                   

    public ICommand SelectDetailTabCommand => new CommunityToolkit.Mvvm.Input.RelayCommand<int>(index =>
    {
        SelectedDetailTabIndex = index;
    });

    protected override void OnSelectedDetailTabIndexChanged()
    {
        _ = UpdateButtonStatesAsync();
    }

    private async Task UpdateButtonStatesAsync()
    {


        // Tab 0 = Boss-Modus
        IsInParentMode = SelectedDetailTabIndex != 0;


        UpdateRefreshState();

        NewCommand.NotifyCanExecuteChanged();
        RefreshCommand.NotifyCanExecuteChanged();
    }

    public async Task ApplyFilterAsync(string? filter)
    {
        if (IsBossMode)
        {
            SearchText = filter;
            await ReloadAsync();
        }
    }


    // ---------------------------------------------------------                  
    // LOAD ASYNC (Boss)
    // ---------------------------------------------------------                  
    public async Task LoadAsync()
    {
        _activeLoader = null;
        _currentParentId = 0;
        IsInParentMode = false;

        try
        {
            await RunWithLoadingAsync(async () =>
            {
                await LoadCountryLookupAsync();
                Items = new ObservableCollection<Models.TblUserProfile>();
                OnPropertyChanged(nameof(HasItems));
                await ReloadCoreAsync();
            });
        }
        catch (Exception ex)
        {
            SimpleLog.Error("Benutzerprofile konnten nicht geladen werden.");
            SimpleLog.Log(ex);
            await Dialog.ShowErrorAsync("Error_Load_Title", "Error_Load_Message");
        }
    }

    // ---------------------------------------------------------
    // INTERNAL LOADER (Boss + Parent)
    // ---------------------------------------------------------
    private async Task LoadInternalAsync(
        int parentId,
        Func<int, Task<IEnumerable<Models.TblUserProfile>>> loader)
    {
        _currentParentId = parentId;
        _activeLoader = loader;

        var items = await loader(parentId);
        Items = new ObservableCollection<Models.TblUserProfile>(items);
        OnPropertyChanged(nameof(HasItems));

        DataSetCount = Items.Count;
    }

    // ---------------------------------------------------------
    // LOAD ITEMS (Boss)
    // ---------------------------------------------------------
    protected override async Task<IEnumerable<Models.TblUserProfile>> LoadItemsAsync()
    {
        if (_activeLoader != null && _currentParentId > 0)
            return await _activeLoader(_currentParentId);

        if (!string.IsNullOrWhiteSpace(SearchText))
            return await Data.SearchUserProfileAsync(SearchText);

        return Items ?? Enumerable.Empty<Models.TblUserProfile>();
    }

    // ---------------------------------------------------------
    // SELECTED ITEM
    // ---------------------------------------------------------
    protected override async Task OnSelectedItemChangedAsync()
    {
        ProfileImage = null;
        SelectProfileImageCommand.NotifyCanExecuteChanged();
        RemoveProfileImageCommand.NotifyCanExecuteChanged();

        // 1. BACK → SelectedItem == null
        if (SelectedItem == null)
        {
            OnPropertyChanged(nameof(IsDetailVisible));
      //      await ClearChildCollectionsAsync();
            SelectedDetailTabIndex = 0;
            return;
        }

        // 2. Parent-Modus → Kinder laden, aber KEIN UI-Rebuild
        //if (IsInParentMode)
        //{
        //    await LoadChildrenAsync(GetId(SelectedItem));
        //    return;
        //}

        // 3. Boss-Modus → volle Detail-Logik
        OnPropertyChanged(nameof(IsDetailVisible));
        await LoadChildrenAsync(GetId(SelectedItem));
        await LoadProfileImageAsync(SelectedItem);
    }

    private async Task SelectProfileImageAsync()
    {
        var item = SelectedItem;
        if (item == null)
            return;

        try
        {
            var picker = new FileOpenPicker { ViewMode = PickerViewMode.Thumbnail };
            InitializeWithWindow.Initialize(picker, WindowNative.GetWindowHandle(App.MainWindow));
            foreach (var extension in new[] { ".jpg", ".jpeg", ".png", ".bmp", ".gif", ".tif", ".tiff", ".ico", ".webp" })
                picker.FileTypeFilter.Add(extension);

            var file = await picker.PickSingleFileAsync();
            if (file == null || !ReferenceEquals(SelectedItem, item))
                return;

            var bytes = await File.ReadAllBytesAsync(file.Path);
            var bitmap = await DecodeProfileImageAsync(bytes);
            if (!ReferenceEquals(SelectedItem, item))
                return;

            item.Filestream = bytes;
            item.ImageMimeType = file.FileType.TrimStart('.').ToLowerInvariant();
            if (item.FilestreamId == Guid.Empty)
                item.FilestreamId = Guid.NewGuid();
            ProfileImage = bitmap;
            RemoveProfileImageCommand.NotifyCanExecuteChanged();
        }
        catch (Exception ex)
        {
            SimpleLog.Log(ex);
            if (ReferenceEquals(SelectedItem, item))
                await Dialog.ShowErrorAsync("Error_ProfileImage_Title", "Error_ProfileImage_Message");
        }
    }

    private void RemoveProfileImage()
    {
        if (SelectedItem == null)
            return;

        SelectedItem.Filestream = null;
        SelectedItem.ImageMimeType = null;
        ProfileImage = null;
        RemoveProfileImageCommand.NotifyCanExecuteChanged();
    }

    private async Task LoadProfileImageAsync(Models.TblUserProfile? item)
    {
        if (item?.Filestream is not { Length: > 0 } bytes)
            return;

        try
        {
            var bitmap = await DecodeProfileImageAsync(bytes);
            if (ReferenceEquals(SelectedItem, item) && ReferenceEquals(item.Filestream, bytes))
                ProfileImage = bitmap;
        }
        catch (Exception ex)
        {
            SimpleLog.Log(ex);
            if (ReferenceEquals(SelectedItem, item) && ReferenceEquals(item.Filestream, bytes))
                await Dialog.ShowErrorAsync("Error_ProfileImage_Title", "Error_ProfileImage_Message");
        }
    }

    private static async Task<BitmapImage> DecodeProfileImageAsync(byte[] bytes)
    {
        using var stream = new MemoryStream(bytes);
        using var randomAccessStream = stream.AsRandomAccessStream();
        var bitmap = new BitmapImage();
        await bitmap.SetSourceAsync(randomAccessStream);
        return bitmap;
    }

    // ---------------------------------------------------------
    // CHILDREN
    // ---------------------------------------------------------
    protected override async Task LoadChildrenAsync(int entityId)
    {
        //await UserProfileCommentViewModel.LoadForUserProfileAsync(entityId);
        //await UserProfileReferenceViewModel.LoadForUserProfileAsync(entityId);

        //await NULLViewModel.LoadUserProfileLookupAsync();
        //await NULLViewModel.LoadForUserProfileAsync(entityId);


        //// ⭐ HIER MUSS DER MODUS GESETZT WERDEN
        //NULLViewModel.IsInParentMode = true;
    }

    //protected override Task ClearChildCollectionsAsync()
    //{
    //    UserProfileCommentViewModel.Items?.Clear();
    //    UserProfileReferenceViewModel.Items?.Clear();
    //  //  NULLViewModel.Items?.Clear();

    //    if (IsBossMode)
    //    {
    //        UserProfileCommentViewModel.SelectedItem = null;
    //        UserProfileReferenceViewModel.SelectedItem = null;
    //   //     NULLViewModel.SelectedItem = null;
    //    }

    //    return Task.CompletedTask;
    //}

    // ---------------------------------------------------------
    // SORTING
    // ---------------------------------------------------------
    protected override object GetSortKey(Models.TblUserProfile item, string column)
        => column switch
        {
            "Id" => item.UserProfileId,
            "Name" => item.Email ?? "",
            _ => ""
        };


    // ---------------------------------------------------------
    // NEW
    // ---------------------------------------------------------
    protected override Task NewAsync()
    {
        return Task.CompletedTask;
    }

    protected override Models.TblUserProfile CreateNewItem()
    {
        _wasEmptyBeforeSave = Items == null || Items.Count == 0;

        return new Models.TblUserProfile
        {
            UserProfileId = _currentParentId
        };
    }

    // ---------------------------------------------------------
    // SAVE
    // ---------------------------------------------------------
    protected override async Task<bool> ValidateBeforeSaveAsync(Models.TblUserProfile item)
    {
        if (item.IsValid())
            return true;

        await Dialog.ShowErrorAsync("Error_UserProfileValidation_Title", "Error_UserProfileValidation_Message");
        return false;
    }

    protected override async Task<Models.TblUserProfile?> SaveItemAsync(Models.TblUserProfile item)
    {
        Models.TblUserProfile saved;
        try
        {
            saved = await Data.UpsertUserProfileAsync(item);
        }
        catch (UserProfileImageConflictException ex)
        {
            SimpleLog.Log(ex);
            await Dialog.ShowErrorAsync("Error_ProfileImageExists_Title", "Error_ProfileImageExists_Message");
            return null;
        }

        if (saved != null)
        {
            SimpleLog.Info($"UserProfile gespeichert. UserProfileId={saved.UserProfileId}.");
            _lookupService.InvalidateAllCaches();
        }

        return saved;
    }

    protected override Task OnBeforeReloadAfterSaveAsync(Models.TblUserProfile item)
    {
        if (_wasEmptyBeforeSave && IsBossMode)
        {
            SearchText = item.Email;
            IsInParentMode = false;
        }

        return Task.CompletedTask;
    }

    // ---------------------------------------------------------
    // DELETE
    // ---------------------------------------------------------
    protected override async Task<bool> DeleteItemAsync(Models.TblUserProfile item)
    {
        if (item.UserProfileId == 0)
            return false;

        await Data.DeleteUserProfileAsync(item.UserProfileId);
        SimpleLog.Info($"UserProfile gelöscht. UserProfileId={item.UserProfileId}.");
        return true;
    }

    protected override Task<bool> ConfirmSaveAsync(Models.TblUserProfile item)
        => Dialog.ShowYesNoAsync("Confirm_Save_Title", "Confirm_Save_Message");

    protected override Task<bool> ConfirmDeleteAsync(Models.TblUserProfile item)
        => Dialog.ShowYesNoAsync("Confirm_Delete_Title", "Confirm_Delete_Message");

    protected override int GetId(Models.TblUserProfile item)
        => item.UserProfileId;

    // ---------------------------------------------------------
    // BACK
    // ---------------------------------------------------------
}
