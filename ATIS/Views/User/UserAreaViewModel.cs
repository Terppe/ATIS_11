using System.Collections.ObjectModel;
using ATIS.Interfaces;
using ATIS.Models;
using ATIS.Services;
using ATIS.Views.Modules.TblUserProfile;
using Microsoft.EntityFrameworkCore;
using Microsoft.UI.Xaml.Media.Imaging;


namespace ATIS.Views.User;


public partial class UserAreaViewModel : ObservableObject
{
    private readonly IDbContextFactory<AtisDbContext> _factory;
    private readonly IDataService _data;
    private readonly IDialogService _dialog;
    private readonly LookupService _lookupService;
    private readonly IUserService _userService;
    private readonly IAuthenticationService _authService;
    private int _loadVersion;
    public event EventHandler? AccountDeleted;
    public UserAreaViewModel(
        IDbContextFactory<AtisDbContext> factory,
        IDialogService dialog,
        LookupService lookupService,
        IUserService user,
        IAuthenticationService authService)
    {
        _factory = factory;
        _data = new DataService(factory, user);
        _dialog = dialog;
        _lookupService = lookupService;
        _userService = user;
        _authService = authService;

        SaveCommand = new AsyncRelayCommand(SaveAsync, () => Item != null && !IsBusy);
        DeleteCommand = new AsyncRelayCommand(DeleteAsync, () => Item != null && !IsBusy);
        SelectProfileImageCommand = new AsyncRelayCommand(SelectProfileImageAsync, () => Item != null && !IsBusy);
        RemoveProfileImageCommand = new RelayCommand(RemoveProfileImage,
            () => Item?.Filestream is { Length: > 0 } && !IsBusy);
    }

    public ObservableCollection<Models.TblCountry> CountryList { get; private set; } = new();

    public IAsyncRelayCommand SaveCommand { get; }
    public IAsyncRelayCommand DeleteCommand { get; }
    public IAsyncRelayCommand SelectProfileImageCommand { get; }
    public IRelayCommand RemoveProfileImageCommand { get; }

    private BitmapImage? _profileImage;
    public BitmapImage? ProfileImage
    {
        get => _profileImage;
        private set => SetProperty(ref _profileImage, value);
    }

    public void ResetProfile()
    {
        _loadVersion++;
        Item = null;
        IsBusy = false;
    }

    public async Task LoadAsync()
    {
        ResetProfile();
        var version = _loadVersion;
        var email = _userService.CurrentUser;
        if (string.IsNullOrWhiteSpace(email))
            return;

        try
        {
            IsBusy = true;

            var countries = await _lookupService.GetCountryListAsync();
            if (!IsCurrentLoad(version, email))
                return;

            await using var db = await _factory.CreateDbContextAsync();
            var profile = await db.TblUserProfiles
                .AsNoTracking()
                .FirstOrDefaultAsync(u => u.Email == email);

            if (!IsCurrentLoad(version, email))
                return;

            if (profile == null)
                throw new InvalidOperationException("The logged-in user profile was not found.");

            CountryList = new ObservableCollection<Models.TblCountry>(countries);
            OnPropertyChanged(nameof(CountryList));
            Item = profile;
        }
        catch (Exception ex)
        {
            SimpleLog.Error("Not able to load user profile.");
            SimpleLog.Log(ex);
            if (IsCurrentLoad(version, email))
                await _dialog.ShowErrorAsync("Error_Load_Title", "Error_Load_Message");
        }
        finally
        {
            if (version == _loadVersion)
                IsBusy = false;
        }
    }

    private bool IsCurrentLoad(int version, string email) =>
        version == _loadVersion &&
        string.Equals(email, _userService.CurrentUser, StringComparison.OrdinalIgnoreCase);


    private TblUserProfile? _item;
    public TblUserProfile? Item
    {
        get => _item;
        set
        {
            if (SetProperty(ref _item, value))
            {
                ProfileImage = null;
                NotifyCommandStates();
                _ = LoadProfileImageAsync(value, _loadVersion, _userService.CurrentUser);
            }
        }
    }

    private bool _isBusy;
    public bool IsBusy
    {
        get => _isBusy;
        set
        {
            if (SetProperty(ref _isBusy, value))
            {
                NotifyCommandStates();
            }
        }
    }

    private void NotifyCommandStates()
    {
        SaveCommand.NotifyCanExecuteChanged();
        DeleteCommand.NotifyCanExecuteChanged();
        SelectProfileImageCommand.NotifyCanExecuteChanged();
        RemoveProfileImageCommand.NotifyCanExecuteChanged();
    }

    private async Task LoadProfileImageAsync(TblUserProfile? item, int version, string email)
    {
        if (item?.Filestream is not { Length: > 0 } bytes)
            return;

        try
        {
            var bitmap = await ProfileImageFiles.DecodeAsync(bytes);
            if (IsCurrentLoad(version, email) && ReferenceEquals(Item, item) && ReferenceEquals(item.Filestream, bytes))
                ProfileImage = bitmap;
        }
        catch (Exception ex)
        {
            SimpleLog.Log(ex);
            if (IsCurrentLoad(version, email) && ReferenceEquals(Item, item) && ReferenceEquals(item.Filestream, bytes))
                await _dialog.ShowErrorAsync("Error_ProfileImage_Title", "Error_ProfileImage_Message");
        }
    }

    private async Task SelectProfileImageAsync()
    {
        var item = Item;
        var email = _userService.CurrentUser;
        var version = _loadVersion;
        if (item == null || !string.Equals(item.Email, email, StringComparison.OrdinalIgnoreCase))
            return;

        try
        {
            IsBusy = true;
            var image = await ProfileImageFiles.PickAsync();
            if (image is not { } selected || !IsCurrentLoad(version, email) || !ReferenceEquals(Item, item))
                return;

            item.Filestream = selected.Bytes;
            item.ImageMimeType = selected.Type;
            if (item.FilestreamId == Guid.Empty)
                item.FilestreamId = Guid.NewGuid();
            ProfileImage = selected.Preview;
        }
        catch (Exception ex)
        {
            SimpleLog.Log(ex);
            if (IsCurrentLoad(version, email) && ReferenceEquals(Item, item))
                await _dialog.ShowErrorAsync("Error_ProfileImage_Title", "Error_ProfileImage_Message");
        }
        finally
        {
            if (IsCurrentLoad(version, email))
                IsBusy = false;
        }
    }

    private void RemoveProfileImage()
    {
        var item = Item;
        if (item == null || !string.Equals(item.Email, _userService.CurrentUser, StringComparison.OrdinalIgnoreCase))
            return;

        item.Filestream = null;
        item.ImageMimeType = null;
        ProfileImage = null;
        NotifyCommandStates();
    }

    private async Task SaveAsync()
    {
        var item = Item;
        if (item is null) return;
        var version = _loadVersion;
        var email = _userService.CurrentUser;

        // nur das eigene Profil
        if (!string.Equals(item.Email, email, StringComparison.OrdinalIgnoreCase))
            return;

        if (!await _dialog.ShowYesNoAsync("Confirm_Save_Title", "Confirm_Save_Message"))
            return;

        if (!IsCurrentLoad(version, email) || !ReferenceEquals(Item, item))
            return;

        if (!item.IsValid())
        {
            await _dialog.ShowErrorAsync("Error_UserProfileValidation_Title", "Error_UserProfileValidation_Message");
            return;
        }

        try
        {
            IsBusy = true;
            var saved = await _data.UpsertUserProfileAsync(item);
            if (saved != null)
            {
                if (IsCurrentLoad(version, email))
                    Item = saved;
                _lookupService.InvalidateAllCaches();
            }
        }
        catch (UserProfileImageConflictException ex)
        {
            SimpleLog.Log(ex);
            if (IsCurrentLoad(version, email))
                await _dialog.ShowErrorAsync("Error_ProfileImageExists_Title", "Error_ProfileImageExists_Message");
        }
        catch (Exception ex)
        {
            SimpleLog.Error("Not able to save user profile.");
            SimpleLog.Log(ex);
            if (IsCurrentLoad(version, email))
                await _dialog.ShowErrorAsync("Error_Save_Title", "Error_Save_Message");
        }
        finally
        {
            if (version == _loadVersion)
                IsBusy = false;
        }
    }

    private async Task DeleteAsync()
    {
        var item = Item;
        if (item is null) return;
        var version = _loadVersion;
        var email = _userService.CurrentUser;

        if (!string.Equals(item.Email, email, StringComparison.OrdinalIgnoreCase))
            return;

        var confirm = await _dialog.ShowYesNoAsync("Confirm_Delete_Title", "Confirm_Delete_Message");
        if (!confirm || !IsCurrentLoad(version, email) || !ReferenceEquals(Item, item))
            return;

        var password = await _dialog.ShowPasswordPromptAsync("Account_Delete_Password_Title", "Account_Delete_Password_Message");
        if (string.IsNullOrWhiteSpace(password) || !IsCurrentLoad(version, email) || !ReferenceEquals(Item, item))
            return;
        try
        {
            IsBusy = true;

            await _authService.DeleteOwnAccountAsync(email, password, CancellationToken.None);

            if (!IsCurrentLoad(version, email))
                return;
            _userService.Clear();
            Item = null;

            await _dialog.ShowInfoAsync("Account_Delete_Done_Title", "Account_Delete_Done_Message");

            AccountDeleted?.Invoke(this, EventArgs.Empty);
        }
        catch (Exception ex)
        {
            SimpleLog.Error("Not able to delete user profile.");
            SimpleLog.Log(ex);
            if (IsCurrentLoad(version, email))
                await _dialog.ShowErrorAsync("Error_Delete_Title", "Error_Delete_Message");
        }
        finally
        {
            if (version == _loadVersion)
                IsBusy = false;
        }
    }
}
