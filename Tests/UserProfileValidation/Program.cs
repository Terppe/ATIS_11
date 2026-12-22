global using TestSupport;

using ATIS.Models;

var item = new TblUserProfile();
Check(!item.IsValid() && item.HasEmailError && item.HasFirstNameError && item.HasLastNameError
    && item.HasPasswordError && item.HasRoleError,
    "An untouched profile must report all five required fields.");

item.Email = "test@example.com";
item.FirstName = "Test";
item.LastName = "User";
item.Password = "secret";
item.Role = "User";
Check(item.IsValid() && !item.HasEmailError && !item.HasFirstNameError && !item.HasLastNameError
    && !item.HasPasswordError && !item.HasRoleError,
    "Correcting the required fields must clear errors.");

item.FirstName = " ";
Check(!item.IsValid() && item.HasFirstNameError && !item.HasEmailError && !item.HasLastNameError,
    "Whitespace-only names must be rejected independently.");

item.FirstName = new string('a', 101);
Check(!item.IsValid() && item.HasFirstNameError, "Overlong names must be rejected.");
item.FirstName = "Test";
item.Password = " ";
Check(!item.IsValid() && item.HasPasswordError && !item.HasRoleError,
    "Whitespace-only passwords must be rejected independently.");
item.Password = "secret";
item.Role = null;
Check(!item.IsValid() && !item.HasPasswordError && item.HasRoleError,
    "Missing roles must be rejected independently.");
item.Role = "User";
Check(item.IsValid(), "Correcting an overlong name must permit saving.");
Console.WriteLine("User profile validation checks passed.");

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

        protected void OnPropertyChanged(string? propertyName = null) { }
    }
}

namespace ATIS.Views.Base
{
    public interface IHierarchicalEntity
    {
        int GetEntityId();
        string GetDisplayName();
    }
}

namespace ATIS.Interfaces
{
    public interface IDataService
    {
        public interface IAuditable
        {
            string Writer { get; set; }
            DateTime WriterDate { get; set; }
            string Updater { get; set; }
            DateTime UpdaterDate { get; set; }
            int CountId { get; set; }
        }
    }
}

namespace WinUI3Localizer
{
    public class Localizer
    {
        public static Localizer Get() => new();
        public string GetLocalizedString(string key) => key;
    }
}
