using System.Numerics;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Automation;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Media;
using Windows.Foundation;

namespace Bureau.Common.Messages;

/// <summary>
/// The family's round accent "+" for adding more files to a list that already shows some. Place
/// it where it rests with no message showing (usually bottom-right of the list), and set
/// <see cref="KeepAbove"/> to the window's <see cref="MessageBar"/>: whenever a message would
/// cover the button, it rises to sit just above the bar, and settles back when the bar closes.
/// The app gives it a tooltip and screen-reader name through x:Uid and handles Click.
/// </summary>
public sealed partial class AddButton : Button
{
    internal const string DefaultNameKey = "AddButtonDefaultName";

    public static readonly DependencyProperty KeepAboveProperty =
        DependencyProperty.Register(nameof(KeepAbove), typeof(MessageBar), typeof(AddButton), new PropertyMetadata(null));

    public AddButton()
    {
        Style = (Style)Application.Current.Resources["AccentButtonStyle"];
        Padding = new Thickness(14);
        CornerRadius = new CornerRadius(24);
        Content = new FontIcon { Glyph = "", FontSize = 18 };

        // Overridden by the app's x:Uid, which XAML applies after construction.
        string name = Strings.Get(DefaultNameKey);
        ToolTipService.SetToolTip(this, name);
        AutomationProperties.SetName(this, name);

        TranslationTransition = new Vector3Transition();
        Loaded += (_, _) => LayoutUpdated += AddButton_LayoutUpdated;
        Unloaded += (_, _) => LayoutUpdated -= AddButton_LayoutUpdated;
    }

    public MessageBar? KeepAbove
    {
        get => (MessageBar?)GetValue(KeepAboveProperty);
        set => SetValue(KeepAboveProperty, value);
    }

    // A lift rather than sharing a StackPanel with the bar, so the button can sit over one panel
    // (Speech's Documents column) while the bar spans the window. It moves by Translation, which
    // layout ignores, so moving it never triggers another layout pass. Every bar change (a row
    // shown or closed, the window resized) ends in a layout pass, so this sees them all.
    private void AddButton_LayoutUpdated(object? sender, object e)
    {
        float lift = KeepAbove is { Visibility: Visibility.Visible } bar && Visibility == Visibility.Visible
            ? (float)AddButtonLift.Above(BoundsAtRest(), BoundsOf(bar))
            : 0;
        if (Translation.Y != -lift)
        {
            Translation = new Vector3(0, -lift, 0);
        }
    }

    // ActualOffset is where layout put the button within its parent, before any Translation.
    private Rect BoundsAtRest() =>
        VisualTreeHelper.GetParent(this) is UIElement parent
            ? parent.TransformToVisual(null).TransformBounds(
                new Rect(ActualOffset.X, ActualOffset.Y, ActualWidth, ActualHeight))
            : Rect.Empty;

    private static Rect BoundsOf(FrameworkElement element) =>
        element.TransformToVisual(null).TransformBounds(new Rect(0, 0, element.ActualWidth, element.ActualHeight));
}
