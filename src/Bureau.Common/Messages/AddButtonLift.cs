using Windows.Foundation;

namespace Bureau.Common.Messages;

// How far AddButton rises to clear the message bar, kept apart from the control so it can be
// tested without a XAML runtime. Both rectangles are in the same coordinates, the button's where
// layout put it before any lift.
internal static class AddButtonLift
{
    // The gap PDF's shared stack left between the button and the bar.
    public const double Gap = 8;

    public static double Above(Rect buttonAtRest, Rect bar)
    {
        bool sharesColumns = bar.Left < buttonAtRest.Right && buttonAtRest.Left < bar.Right;
        bool reachesButton = bar.Top < buttonAtRest.Bottom + Gap && buttonAtRest.Top < bar.Bottom;
        return sharesColumns && reachesButton ? buttonAtRest.Bottom + Gap - bar.Top : 0;
    }
}
