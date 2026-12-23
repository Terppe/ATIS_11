global using TestSupport;

using ATIS.Interfaces;
using ATIS.Models;
using ATIS.Services;
using ATIS.Views.Modules.TblUserProfile;
using ATIS.Views.User;
using Microsoft.EntityFrameworkCore;
using Microsoft.UI.Xaml.Media.Imaging;

var user = new TestUser { CurrentUser = "first@example.com" };
var dialog = new TestDialog();
var profile = new TblUserProfile { Email = user.CurrentUser, IsValidResult = true };
var factory = new TestFactory(profile);
var auth = new TestAuth();
var vm = new UserAreaViewModel(factory, dialog, new LookupService(), user, auth);
await vm.LoadAsync();
Check(ReferenceEquals(vm.Item, profile), "The authenticated user's profile must load.");

profile.IsValidResult = false;
await vm.SaveCommand.ExecuteAsync(null);
Check(DataService.Saves == 0 && dialog.LastError == "Error_UserProfileValidation_Title",
    "Invalid profiles must not be saved.");
profile.IsValidResult = true;

var firstBytes = new byte[] { 1, 2, 3 };
ProfileImageFiles.PickResult = Task.FromResult<(byte[], string, BitmapImage)?>(
    (firstBytes, "png", new BitmapImage()));
await vm.SelectProfileImageCommand.ExecuteAsync(null);
Check(ReferenceEquals(profile.Filestream, firstBytes) && profile.ImageMimeType == "png" &&
    profile.FilestreamId != Guid.Empty && vm.ProfileImage != null,
    "Selecting an image must update the current profile and preview.");
await vm.SaveCommand.ExecuteAsync(null);
Check(DataService.Saves == 1 && ReferenceEquals(DataService.LastSaved?.Filestream, firstBytes),
    "Saving must persist the selected image through the profile service.");
DataService.NextException = new UserProfileImageConflictException();
await vm.SaveCommand.ExecuteAsync(null);
Check(DataService.Saves == 1 && dialog.LastError == "Error_ProfileImageExists_Title",
    "A conflicting profile image must be reported without claiming a successful save.");

ProfileImageFiles.PickResult = Task.FromResult<(byte[], string, BitmapImage)?>(null);
await vm.SelectProfileImageCommand.ExecuteAsync(null);
Check(ReferenceEquals(profile.Filestream, firstBytes), "Cancelling selection must preserve the previous picture.");
ProfileImageFiles.PickResult = Task.FromException<(byte[], string, BitmapImage)?>(new IOException("Invalid image"));
await vm.SelectProfileImageCommand.ExecuteAsync(null);
Check(ReferenceEquals(profile.Filestream, firstBytes) && dialog.LastError == "Error_ProfileImage_Title",
    "Unreadable images must be reported without destroying the previous picture.");

vm.RemoveProfileImageCommand.Execute(null);
Check(profile.Filestream == null && profile.ImageMimeType == null && vm.ProfileImage == null,
    "Removing a picture must clear image data and the preview.");
await vm.SaveCommand.ExecuteAsync(null);
Check(DataService.Saves == 2 && DataService.LastSaved?.Filestream == null,
    "Saving after removal must persist the removal.");

var pending = new TaskCompletionSource<(byte[], string, BitmapImage)?>();
ProfileImageFiles.PickResult = pending.Task;
var selection = vm.SelectProfileImageCommand.ExecuteAsync(null);
Check(!vm.SaveCommand.CanExecute(null) && !vm.DeleteCommand.CanExecute(null),
    "Saving and deleting must be disabled while the picker is open.");
vm.ResetProfile();
user.CurrentUser = "second@example.com";
var other = new TblUserProfile { Email = user.CurrentUser, IsValidResult = true };
factory.Profiles.Add(other);
await vm.LoadAsync();
pending.SetResult((new byte[] { 9 }, "jpg", new BitmapImage()));
await selection;
Check(ReferenceEquals(vm.Item, other) && other.Filestream == null && vm.ProfileImage == null,
    "A picker result must not alter a different user's profile after navigation or login changes.");

var oldSaves = DataService.Saves;
other.Email = "someone-else@example.com";
await vm.SaveCommand.ExecuteAsync(null);
Check(DataService.Saves == oldSaves, "The user area must never save a different account.");
other.Email = user.CurrentUser;
var confirmation = new TaskCompletionSource<bool>();
dialog.ConfirmResult = confirmation.Task;
var deletion = vm.DeleteCommand.ExecuteAsync(null);
vm.ResetProfile();
user.CurrentUser = "third@example.com";
confirmation.SetResult(true);
await deletion;
Check(auth.DeleteCalls == 0 && user.CurrentUser == "third@example.com",
    "A pending account deletion must not affect a later session.");
Console.WriteLine("User area checks passed.");

static void Check(bool condition, string message)
{
    if (!condition)
        throw new InvalidOperationException(message);
}

namespace TestSupport
{
    public class ObservableObject
    {
        protected bool SetProperty<T>(ref T field, T value)
        {
            if (EqualityComparer<T>.Default.Equals(field, value))
                return false;
            field = value;
            return true;
        }
        protected void OnPropertyChanged(string? name = null) { }
    }

    public interface IAsyncRelayCommand
    {
        Task ExecuteAsync(object? parameter);
        bool CanExecute(object? parameter);
        void NotifyCanExecuteChanged();
    }

    public interface IRelayCommand
    {
        void Execute(object? parameter);
        bool CanExecute(object? parameter);
        void NotifyCanExecuteChanged();
    }

    public sealed class AsyncRelayCommand(Func<Task> action, Func<bool> canExecute) : IAsyncRelayCommand
    {
        public Task ExecuteAsync(object? parameter) => action();
        public bool CanExecute(object? parameter) => canExecute();
        public void NotifyCanExecuteChanged() { }
    }

    public sealed class RelayCommand(Action action, Func<bool> canExecute) : IRelayCommand
    {
        public void Execute(object? parameter) => action();
        public bool CanExecute(object? parameter) => canExecute();
        public void NotifyCanExecuteChanged() { }
    }

    public sealed class TestUser : IUserService
    {
        public string CurrentUser { get; set; } = "";
        public void Clear() => CurrentUser = "";
    }

    public sealed class TestDialog : IDialogService
    {
        public string? LastError { get; private set; }
        public Task<bool> ConfirmResult { get; set; } = Task.FromResult(true);
        public Task<bool> ShowYesNoAsync(string title, string message) => ConfirmResult;
        public Task ShowErrorAsync(string title, string message) { LastError = title; return Task.CompletedTask; }
        public Task ShowInfoAsync(string title, string message) => Task.CompletedTask;
        public Task<string?> ShowPasswordPromptAsync(string title, string message) => Task.FromResult<string?>(null);
    }

    public sealed class TestAuth : IAuthenticationService
    {
        public int DeleteCalls { get; private set; }
        public Task DeleteOwnAccountAsync(string email, string password, CancellationToken token)
        {
            DeleteCalls++;
            return Task.CompletedTask;
        }
    }

    public sealed class TestFactory(TblUserProfile profile) : IDbContextFactory<AtisDbContext>
    {
        public List<TblUserProfile> Profiles { get; } = [profile];
        public Task<AtisDbContext> CreateDbContextAsync() => Task.FromResult(new AtisDbContext(Profiles));
    }

    public static class SimpleLog
    {
        public static void Error(string message) { }
        public static void Log(Exception exception) { }
    }
}

namespace ATIS.Models
{
    public sealed class TblCountry { }
    public sealed class TblUserProfile
    {
        public string? Email { get; set; }
        public byte[]? Filestream { get; set; }
        public string? ImageMimeType { get; set; }
        public Guid FilestreamId { get; set; }
        public bool IsValidResult { get; set; }
        public bool IsValid() => IsValidResult;
    }
}

namespace Microsoft.UI.Xaml.Media.Imaging
{
    public sealed class BitmapImage { }
}

namespace ATIS.Views.Modules.TblUserProfile
{
    internal static class ProfileImageFiles
    {
        public static Task<(byte[] Bytes, string Type, BitmapImage Preview)?> PickResult { get; set; } =
            Task.FromResult<(byte[], string, BitmapImage)?>(null);
        public static Task<(byte[] Bytes, string Type, BitmapImage Preview)?> PickAsync() => PickResult;
        public static Task<BitmapImage> DecodeAsync(byte[] bytes) => Task.FromResult(new BitmapImage());
    }
}

namespace ATIS.Interfaces
{
    public interface IUserService { string CurrentUser { get; } void Clear(); }
    public interface IDataService { Task<TblUserProfile> UpsertUserProfileAsync(TblUserProfile item); }
    public interface IAuthenticationService
    {
        Task DeleteOwnAccountAsync(string email, string password, CancellationToken token);
    }
    public interface IDialogService
    {
        Task<bool> ShowYesNoAsync(string title, string message);
        Task ShowErrorAsync(string title, string message);
        Task ShowInfoAsync(string title, string message);
        Task<string?> ShowPasswordPromptAsync(string title, string message);
    }
}

namespace ATIS.Services
{
    internal sealed class UserProfileImageConflictException : Exception { }
    public sealed class LookupService
    {
        public Task<List<TblCountry>> GetCountryListAsync() => Task.FromResult(new List<TblCountry>());
        public void InvalidateAllCaches() { }
    }
    public sealed class AtisDbContext(List<TblUserProfile> profiles) : IAsyncDisposable
    {
        public List<TblUserProfile> TblUserProfiles => profiles;
        public ValueTask DisposeAsync() => ValueTask.CompletedTask;
    }
    public sealed class DataService : IDataService
    {
        public DataService(IDbContextFactory<AtisDbContext> factory, IUserService user) { }
        public static int Saves { get; private set; }
        public static TblUserProfile? LastSaved { get; private set; }
        public static Exception? NextException { get; set; }
        public Task<TblUserProfile> UpsertUserProfileAsync(TblUserProfile item)
        {
            if (NextException is { } exception)
            {
                NextException = null;
                throw exception;
            }
            Saves++;
            LastSaved = item;
            return Task.FromResult(item);
        }
    }
}

namespace Microsoft.EntityFrameworkCore
{
    public interface IDbContextFactory<T>
    {
        Task<T> CreateDbContextAsync();
    }
    public static class EntityFrameworkQueryableExtensions
    {
        public static IEnumerable<T> AsNoTracking<T>(this IEnumerable<T> source) => source;
        public static Task<T?> FirstOrDefaultAsync<T>(this IEnumerable<T> source, Func<T, bool> predicate) =>
            Task.FromResult(source.FirstOrDefault(predicate));
    }
}
