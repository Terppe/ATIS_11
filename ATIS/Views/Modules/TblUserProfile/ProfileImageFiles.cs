using System.Runtime.InteropServices.WindowsRuntime;
using Microsoft.UI.Xaml.Media.Imaging;
using Windows.Storage.Pickers;
using WinRT.Interop;

namespace ATIS.Views.Modules.TblUserProfile;

internal static class ProfileImageFiles
{
    internal static async Task<(byte[] Bytes, string Type, BitmapImage Preview)?> PickAsync()
    {
        var picker = new FileOpenPicker { ViewMode = PickerViewMode.Thumbnail };
        InitializeWithWindow.Initialize(picker, WindowNative.GetWindowHandle(App.MainWindow));
        foreach (var extension in new[] { ".jpg", ".jpeg", ".png", ".bmp", ".gif", ".tif", ".tiff", ".ico", ".webp" })
            picker.FileTypeFilter.Add(extension);

        var file = await picker.PickSingleFileAsync();
        if (file == null)
            return null;

        var bytes = await File.ReadAllBytesAsync(file.Path);
        var bitmap = await DecodeAsync(bytes);
        return (bytes, file.FileType.TrimStart('.').ToLowerInvariant(), bitmap);
    }

    internal static async Task<BitmapImage> DecodeAsync(byte[] bytes)
    {
        using var stream = new MemoryStream(bytes);
        using var randomAccessStream = stream.AsRandomAccessStream();
        var bitmap = new BitmapImage();
        await bitmap.SetSourceAsync(randomAccessStream);
        return bitmap;
    }
}
