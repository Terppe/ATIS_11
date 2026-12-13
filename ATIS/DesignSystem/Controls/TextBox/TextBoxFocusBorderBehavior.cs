using System.Runtime.CompilerServices;
using Microsoft.UI.Xaml;
using WinUITextBox = Microsoft.UI.Xaml.Controls.TextBox;

namespace ATIS.DesignSystem.Controls.TextBox;

public static class TextBoxFocusBorderBehavior
{
    private static readonly ConditionalWeakTable<WinUITextBox, FocusBorderState> States = new();

    public static readonly DependencyProperty FocusedBorderThicknessProperty =
        DependencyProperty.RegisterAttached(
            "FocusedBorderThickness",
            typeof(Thickness),
            typeof(TextBoxFocusBorderBehavior),
            new PropertyMetadata(new Thickness(0), OnFocusedBorderThicknessChanged));

    public static Thickness GetFocusedBorderThickness(DependencyObject element) =>
        (Thickness)element.GetValue(FocusedBorderThicknessProperty);

    public static void SetFocusedBorderThickness(DependencyObject element, Thickness value) =>
        element.SetValue(FocusedBorderThicknessProperty, value);

    private static void OnFocusedBorderThicknessChanged(
        DependencyObject element,
        DependencyPropertyChangedEventArgs args)
    {
        if (element is not WinUITextBox textBox)
            return;

        if (States.TryGetValue(textBox, out var previousState))
        {
            previousState.Detach();
            States.Remove(textBox);
        }

        var focusedThickness = (Thickness)args.NewValue;
        if (focusedThickness.Left == 0 &&
            focusedThickness.Top == 0 &&
            focusedThickness.Right == 0 &&
            focusedThickness.Bottom == 0)
            return;

        var state = new FocusBorderState(textBox, focusedThickness);
        States.Add(textBox, state);
        state.Attach();
    }

    private sealed class FocusBorderState(WinUITextBox textBox, Thickness focusedThickness)
    {
        private object? _previousLocalThickness;
        private bool _isApplied;
        private readonly ResourceDictionary _resources = new()
        {
            Source = new Uri("ms-appx:///DesignSystem/Controls/TextBox/TextBoxWrapResources.xaml")
        };

        public void Attach()
        {
            textBox.GotFocus += OnGotFocus;
            textBox.LostFocus += OnLostFocus;
            textBox.Resources.MergedDictionaries.Add(_resources);

            if (textBox.FocusState != FocusState.Unfocused)
                Apply();
        }

        public void Detach()
        {
            textBox.GotFocus -= OnGotFocus;
            textBox.LostFocus -= OnLostFocus;
            Restore();
            textBox.Resources.MergedDictionaries.Remove(_resources);
        }

        private void Apply()
        {
            if (_isApplied)
                return;

            _previousLocalThickness = textBox.ReadLocalValue(WinUITextBox.BorderThicknessProperty);
            textBox.BorderThickness = focusedThickness;
            _isApplied = true;
        }

        private void Restore()
        {
            if (!_isApplied)
                return;

            if (_previousLocalThickness == DependencyProperty.UnsetValue)
                textBox.ClearValue(WinUITextBox.BorderThicknessProperty);
            else
                textBox.SetValue(WinUITextBox.BorderThicknessProperty, _previousLocalThickness);

            _isApplied = false;
        }

        private void OnGotFocus(object sender, RoutedEventArgs args) => Apply();

        private void OnLostFocus(object sender, RoutedEventArgs args) => Restore();
    }
}
