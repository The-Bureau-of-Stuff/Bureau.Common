using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Automation;
using Microsoft.UI.Xaml.Controls;

namespace Bureau.Common.Help;

/// <summary>
/// The "?" title-row button, placed just left of the About (i) button and drawn the same way.
/// The app handles Click, with the same call as its F1 key (<see cref="HelpKey"/>).
/// </summary>
public sealed partial class HelpButton : Button
{
    internal const string NameKey = "HelpButtonName";

    public HelpButton()
    {
        Style = (Style)Application.Current.Resources["IconButtonStyle"];
        // Segoe Fluent "Unknown": a question mark in a circle, the pair to About's circled i (E946).
        Content = new FontIcon { Glyph = "", FontSize = 16 };

        string name = Strings.Get(NameKey);
        ToolTipService.SetToolTip(this, name);
        AutomationProperties.SetName(this, name);
    }
}
