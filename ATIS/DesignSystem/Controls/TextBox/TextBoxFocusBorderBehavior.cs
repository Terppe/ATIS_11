using System.Runtime.CompilerServices;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Media;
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
        private readonly Dictionary<string, object?> _previousResources = new();

        public void Attach()
        {
            textBox.GotFocus += OnGotFocus;
            textBox.LostFocus += OnLostFocus;
            ApplyTextBoxResources();

            if (textBox.FocusState != FocusState.Unfocused)
                Apply();
        }

        public void Detach()
        {
            textBox.GotFocus -= OnGotFocus;
            textBox.LostFocus -= OnLostFocus;
            Restore();
            RestoreTextBoxResources();
        }

        private void ApplyTextBoxResources()
        {
            SetLocalResource("TextControlBackgroundPointerOver", textBox.Background);
            SetLocalResource("TextControlBorderBrushPointerOver", textBox.BorderBrush);
            SetLocalResource("TextControlBorderBrushFocused", GetAccentBrush());
            SetLocalResource("TextControlBackgroundFocused", textBox.Background);
        }

        private void SetLocalResource(string key, object value)
        {
            if (!_previousResources.ContainsKey(key))
            {
                textBox.Resources.TryGetValue(key, out var previous);
                _previousResources[key] = previous;
            }

            textBox.Resources[key] = value;
        }

        private void RestoreTextBoxResources()
        {
            foreach (var (key, previous) in _previousResources)
            {
                if (previous is null)
                    textBox.Resources.Remove(key);
                else
                    textBox.Resources[key] = previous;
            }

            _previousResources.Clear();
        }

        private static SolidColorBrush GetAccentBrush()
        {
            if (Application.Current.Resources.TryGetValue("SystemAccentColor", out var accent) &&
                accent is Windows.UI.Color accentColor)
                return new SolidColorBrush(accentColor);

            return new SolidColorBrush(Microsoft.UI.Colors.DodgerBlue);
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
