using System.Runtime.CompilerServices;
using Microsoft.UI.Xaml.Controls;
using WinUITextBox = Microsoft.UI.Xaml.Controls.TextBox;

namespace ATIS.DesignSystem.Controls.TextBox;

public static class TextBoxFocusBorderBehavior
{
    private static readonly ConditionalWeakTable<Control, FocusBorderState> States = new();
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
        if (element is not WinUITextBox && element is not PasswordBox && element is not AutoSuggestBox)
            return;

        var control = (Control)element;
        if (States.TryGetValue(control, out var previousState))
        {
            previousState.Detach();
            States.Remove(control);
        }

        var focusedThickness = (Thickness)args.NewValue;
        if (focusedThickness.Left == 0 &&
            focusedThickness.Top == 0 &&
            focusedThickness.Right == 0 &&
            focusedThickness.Bottom == 0)
            return;

        var state = new FocusBorderState(control, focusedThickness);
        States.Add(control, state);
        state.Attach();
    }

    private sealed class FocusBorderState(Control control, Thickness focusedThickness)
    {
        private object? _previousLocalThickness;
        private bool _isApplied;
        private readonly ResourceDictionary _resources = new()
        {
            Source = new Uri("ms-appx:///DesignSystem/Controls/TextBox/TextBoxWrapResources.xaml")
        };
        public void Attach()
        {
            control.GotFocus += OnGotFocus;
            control.LostFocus += OnLostFocus;
            control.Resources.MergedDictionaries.Add(_resources);

            if (control.FocusState != FocusState.Unfocused)
                Apply();
        }

        public void Detach()
        {
            control.GotFocus -= OnGotFocus;
            control.LostFocus -= OnLostFocus;
            Restore();
            control.Resources.MergedDictionaries.Remove(_resources);
        }

        private void Apply()
        {
            if (_isApplied)
                return;

            _previousLocalThickness = control.ReadLocalValue(Control.BorderThicknessProperty);
            control.BorderThickness = focusedThickness;
            _isApplied = true;
        }

        private void Restore()
        {
            if (!_isApplied)
                return;

            if (_previousLocalThickness == DependencyProperty.UnsetValue)
                control.ClearValue(Control.BorderThicknessProperty);
            else
                control.SetValue(Control.BorderThicknessProperty, _previousLocalThickness);

            _isApplied = false;
        }

        private void OnGotFocus(object sender, RoutedEventArgs args) => Apply();
        private void OnLostFocus(object sender, RoutedEventArgs args) => Restore();
    }
}
