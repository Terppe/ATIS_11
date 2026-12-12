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
        private readonly Thickness _normalThickness = textBox.BorderThickness;

        public void Attach()
        {
            textBox.GotFocus += OnGotFocus;
            textBox.LostFocus += OnLostFocus;

            if (textBox.FocusState != FocusState.Unfocused)
                textBox.BorderThickness = focusedThickness;
        }

        public void Detach()
        {
            textBox.GotFocus -= OnGotFocus;
            textBox.LostFocus -= OnLostFocus;
            textBox.BorderThickness = _normalThickness;
        }

        private void OnGotFocus(object sender, RoutedEventArgs args) =>
            textBox.BorderThickness = focusedThickness;

        private void OnLostFocus(object sender, RoutedEventArgs args) =>
            textBox.BorderThickness = _normalThickness;
    }
}
