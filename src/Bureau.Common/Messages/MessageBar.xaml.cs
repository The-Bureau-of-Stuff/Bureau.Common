using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Automation.Peers;
using Microsoft.UI.Xaml.Controls;

namespace Bureau.Common.Messages;

/// <summary>
/// The family's one place for messages: saved, skipped, copied, errors. Float it over the bottom
/// of the content area rather than giving it a layout row, so the content never shifts when a
/// message appears. It holds one row per message key and hides itself when it has none.
/// </summary>
public sealed partial class MessageBar : UserControl
{
    private readonly MessageRows _rows = new();

    public MessageBar()
    {
        InitializeComponent();
        RowsList.ItemsSource = _rows.Items;
    }

    /// <summary>Shows a row, replacing the one already showing with the same key.</summary>
    public void Show(string key, MessageSeverity severity, string text, params MessageAction[] actions)
    {
        _rows.Show(new Message(key, severity, text, actions));
        Visibility = Visibility.Visible;
        AnnounceToScreenReader(severity, text);
    }

    /// <summary>Closes the row with this key, if one is showing.</summary>
    public void Close(string key)
    {
        _rows.Close(key);
        if (_rows.Items.Count == 0)
        {
            Visibility = Visibility.Collapsed;
        }
    }

    // A UserControl has no automation peer of its own, and the announcement needs one to come from.
    protected override AutomationPeer OnCreateAutomationPeer() => new FrameworkElementAutomationPeer(this);

    // InfoBar raises the same notification when it opens; without it a screen reader says nothing
    // until the user goes looking.
    private void AnnounceToScreenReader(MessageSeverity severity, string text)
    {
        FrameworkElementAutomationPeer.CreatePeerForElement(this).RaiseNotificationEvent(
            AutomationNotificationKind.Other,
            AutomationNotificationProcessing.ImportantMostRecent,
            string.Format(Strings.Get("MessageAnnouncementFormat"), SeverityName(severity), text),
            "Bureau.Common.MessageBar");
    }

    private void ActionButton_Click(object sender, RoutedEventArgs e) =>
        ((MessageAction)((FrameworkElement)sender).DataContext).Invoke();

    private void CloseButton_Click(object sender, RoutedEventArgs e) =>
        Close(((Message)((FrameworkElement)sender).DataContext).Key);

    // InfoBar's glyphs (InfoBar_themeresources.xaml), drawn over its F136 filled circle.
    public static string SeverityGlyph(MessageSeverity severity) => severity switch
    {
        MessageSeverity.Error => "",
        MessageSeverity.Warning => "",
        MessageSeverity.Success => "",
        _ => "",
    };

    public static string SeverityName(MessageSeverity severity) => Strings.Get(SeverityNameKey(severity));

    internal static string SeverityNameKey(MessageSeverity severity) => $"MessageSeverity{severity}";

    // x:Bind can pass a string literal but not an enum one, so the template names the severity.
    public static Visibility ShownFor(MessageSeverity severity, string severityName) =>
        severity.ToString() == severityName ? Visibility.Visible : Visibility.Collapsed;
}
