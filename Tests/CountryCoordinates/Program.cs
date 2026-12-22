global using TestSupport;

using System.Globalization;
using ATIS.Models;

foreach (var culture in new[] { "de-DE", "en-US" })
{
    CultureInfo.CurrentCulture = CultureInfo.GetCultureInfo(culture);
    var country = new TblCountry { Latitude = 10.25, Longitude = -20.5 };
    Check(country.LatitudeText == "10.25" && country.LongitudeText == "-20.5", "Loaded coordinates");

    country.LatitudeText = "31,75";
    country.LongitudeText = "-7.25";
    Check(country.Latitude == 31.75 && country.Longitude == -7.25, "Comma and point");
    Check(TblCountry.TryParseCoordinate(country.LatitudeText, out _), "Valid latitude");

    foreach (var invalid in new[] { "", "-", "1,2.3", "NaN", "1e999" })
    {
        country.LatitudeText = invalid;
        Check(!TblCountry.TryParseCoordinate(country.LatitudeText, out _), "Invalid coordinate");
        Check(country.Latitude == 31.75, "Invalid input preserves numeric value");
    }

    country.LatitudeText = "-12.125";
    Check(country.Latitude == -12.125, "Correcting invalid input");
}

Console.WriteLine("Country coordinate checks passed.");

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

namespace WinUI3Localizer
{
    public class Localizer
    {
        public static Localizer Get() => new();
        public string GetLocalizedString(string key) => key;
    }
}
