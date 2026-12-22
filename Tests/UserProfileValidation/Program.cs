global using TestSupport;

using ATIS.DesignSystem.Converters;
using ATIS.Models;

var item = new TblUserProfile();
Check(item.StartDate is null && item.EndDate is null && item.BirthDate is null,
    "New profiles must leave optional SQL datetime fields null instead of year 1.");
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

Check(item.ProfilePicture == null, "A new profile must not create an empty image record.");
var imageBytes = new byte[] { 1, 2, 3 };
var streamId = Guid.NewGuid();
item.Filestream = imageBytes;
item.ImageMimeType = "png";
item.FilestreamId = streamId;
Check(item.ProfilePicture is { Filestream: var storedBytes, ImageMimeType: "png" } &&
    ReferenceEquals(storedBytes, imageBytes) && item.ProfilePicture.FilestreamId == streamId,
    "Profile image edits must target Tbl81Image rather than duplicate profile fields.");
item.ProfilePicture = new Tbl81Image
{
    ImageId = 7, UserProfileId = 42, Filestream = imageBytes,
    ImageMimeType = "jpg", FilestreamId = streamId
};
Check(ReferenceEquals(item.Filestream, imageBytes) && item.ImageMimeType == "jpg" && item.FilestreamId == streamId,
    "Images loaded through the relationship must be visible to existing profile editors.");
item.Filestream = null;
item.ImageMimeType = null;
Check(item.ProfilePicture.ImageId == 7 && item.ProfilePicture.Filestream == null,
    "Removing a profile picture must mark the existing image for removal, not lose its identity.");
item.ProfilePicture = null;
Check(item.Filestream == null && item.ImageMimeType == null && item.FilestreamId == Guid.Empty,
    "Profiles without an image must remain readable after deletion.");

var dateConverter = new DateConverter();
item.BirthDate = new DateTime(1990, 5, 12);
Check((DateTime)dateConverter.ConvertBack(
    dateConverter.Convert(item.BirthDate, typeof(string), null!, ""),
    typeof(DateTime?), null!, "") == item.BirthDate,
    "Existing birth dates must survive conversion through the editor.");
foreach (var emptyDate in new[] { "", " " })
{
    item.BirthDate = (DateTime?)dateConverter.ConvertBack(emptyDate, typeof(DateTime?), null!, "");
    Check(item.BirthDate is null && item.IsValid(),
        "Clearing an optional birth date must produce null and still permit saving.");
}
Check(ReferenceEquals(dateConverter.ConvertBack("not a date", typeof(DateTime?), null!, ""),
    DependencyProperty.UnsetValue), "Invalid date text must not overwrite an existing date.");
Check(ReferenceEquals(dateConverter.ConvertBack("", typeof(DateTime), null!, ""),
    DependencyProperty.UnsetValue), "Required date bindings must retain their existing behavior.");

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
    public static class DependencyProperty
    {
        public static object UnsetValue { get; } = new();
    }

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

namespace Microsoft.UI.Xaml.Data
{
    public interface IValueConverter
    {
        object Convert(object value, Type targetType, object parameter, string language);
        object ConvertBack(object value, Type targetType, object parameter, string language);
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

namespace ATIS.Models
{
    public class Tbl75Species
    {
        public string? GenusName { get; set; }
        public string? SpeciesName { get; set; }
        public string? Subspecies { get; set; }
        public string? Divers { get; set; }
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
