using Bureau.Common.Messages;
using Windows.Foundation;

namespace Bureau.Common.Tests;

// A 48 px button resting bottom-right of an 800 x 600 window, 8 px up, as Images places it.
public class AddButtonLiftTests
{
    private static readonly Rect Button = new(728, 544, 48, 48);

    [Fact]
    public void BarAcrossTheBottom_LiftsTheButtonToAGapAboveIt()
    {
        var bar = new Rect(12, 544, 776, 48);

        double lift = AddButtonLift.Above(Button, bar);

        Assert.Equal(bar.Top - AddButtonLift.Gap, Button.Bottom - lift);
    }

    [Fact]
    public void TallerBar_LiftsItFurther()
    {
        double oneRow = AddButtonLift.Above(Button, new Rect(12, 544, 776, 48));
        double twoRows = AddButtonLift.Above(Button, new Rect(12, 496, 776, 96));

        Assert.Equal(48, twoRows - oneRow);
    }

    // Speech's case turned round: the button over one column, a bar that only covers another.
    [Fact]
    public void BarBesideTheButton_LeavesItWhereItIs()
    {
        Assert.Equal(0, AddButtonLift.Above(Button, new Rect(12, 544, 600, 48)));
    }

    [Fact]
    public void BarAlreadyClearOfTheButton_LeavesItWhereItIs()
    {
        Assert.Equal(0, AddButtonLift.Above(Button, new Rect(12, 0, 776, 48)));
    }

    // Only just touching: the gap would be under 8 px, so it still rises.
    [Fact]
    public void BarJustBelowTheButton_KeepsTheFullGap()
    {
        var bar = new Rect(12, Button.Bottom + 2, 776, 40);

        Assert.Equal(AddButtonLift.Gap - 2, AddButtonLift.Above(Button, bar));
    }

    [Fact]
    public void ButtonNotLaidOut_IsNeverLifted()
    {
        Assert.Equal(0, AddButtonLift.Above(Rect.Empty, new Rect(12, 544, 776, 48)));
    }
}
