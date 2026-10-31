using System.Runtime.InteropServices;
using Microsoft.UI;
using Microsoft.UI.Text;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Automation;
using Microsoft.UI.Xaml.Automation.Peers;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Input;
using Microsoft.UI.Xaml.Media;
using Windows.Foundation;
using Windows.Graphics;
using Windows.System;
using WinRT.Interop;

namespace Bureau.Common.Help;

/// <summary>
/// The Help window every Bureau app shares: the app's topics listed on the left, the chosen one's
/// text on the right. Entirely offline; the text is whatever the app passes in.
/// </summary>
public sealed partial class HelpWindow : Window
{
    private const int WmGetIcon = 0x007F;
    private const int IconBig = 1;
    private const int IconSmall = 0;

    // One per process: each app instance has one main window, and a second F1 should bring the
    // open Help back rather than stack another copy.
    private static HelpWindow? _open;

    [DllImport("user32.dll")]
    private static extern IntPtr SendMessage(IntPtr hwnd, int message, IntPtr wParam, IntPtr lParam);

    /// <summary>
    /// Opens Help for <paramref name="owner"/>, or brings the open one to the front. Help closes
    /// when its owner does, so it never keeps the app running on its own.
    /// </summary>
    public static void Show(Window owner, string productName, IReadOnlyList<HelpTopic> topics)
    {
        if (_open is null)
        {
            _open = new HelpWindow(owner, productName, topics);
            _open.Closed += (_, _) => _open = null;
        }

        _open.Activate();
    }

    private HelpWindow(Window owner, string productName, IReadOnlyList<HelpTopic> topics)
    {
        InitializeComponent();
        Title = string.Format(Strings.Get("HelpWindowTitleFormat"), productName);
        TitleBarTheme.Follow(this, RootGrid);
        SizeAndIconFrom(owner);

        var escape = new KeyboardAccelerator { Key = VirtualKey.Escape };
        escape.Invoked += (_, args) =>
        {
            args.Handled = true;
            Close();
        };
        RootGrid.KeyboardAccelerators.Add(escape);

        TopicList.ItemsSource = topics;
        if (topics.Count > 0)
        {
            TopicList.SelectedIndex = 0;
        }

        TypedEventHandler<object, WindowEventArgs> closeWithOwner = (_, _) => Close();
        owner.Closed += closeWithOwner;
        Closed += (_, _) => owner.Closed -= closeWithOwner;
    }

    // AppWindow sizes in physical pixels, so scale by the owner's DPI (this window's own XamlRoot
    // doesn't exist until it has been shown). The icon is copied from the owner's window rather
    // than asked of the app: every app already sets it there with AppWindow.SetIcon.
    private void SizeAndIconFrom(Window owner)
    {
        double scale = owner.Content.XamlRoot?.RasterizationScale ?? 1.0;
        AppWindow.Resize(new SizeInt32((int)(820 * scale), (int)(580 * scale)));

        IntPtr ownerHwnd = WindowNative.GetWindowHandle(owner);
        IntPtr icon = SendMessage(ownerHwnd, WmGetIcon, IconBig, IntPtr.Zero);
        if (icon == IntPtr.Zero)
        {
            icon = SendMessage(ownerHwnd, WmGetIcon, IconSmall, IntPtr.Zero);
        }

        if (icon != IntPtr.Zero)
        {
            AppWindow.SetIcon(Win32Interop.GetIconIdFromIcon(icon));
        }
    }

    private void TopicList_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (TopicList.SelectedItem is HelpTopic topic)
        {
            TopicTitleText.Text = topic.Title;
            ShowBody(HelpBody.Parse(topic.Body));
            TopicScroller.ChangeView(null, 0, null, disableAnimation: true);
        }
    }

    private void ShowBody(IReadOnlyList<HelpBlock> blocks)
    {
        TopicBodyGrid.Children.Clear();
        TopicBodyGrid.RowDefinitions.Clear();
        foreach (HelpBlock block in blocks)
        {
            int row = TopicBodyGrid.RowDefinitions.Count;
            TopicBodyGrid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
            switch (block)
            {
                case HelpParagraph paragraph:
                    AddSpanning(row, new TextBlock
                    {
                        Text = paragraph.Text,
                        TextWrapping = TextWrapping.Wrap,
                        IsTextSelectionEnabled = true,
                        LineHeight = 22,
                        Margin = new Thickness(0, row == 0 ? 0 : 4, 0, 4),
                    });
                    break;

                case HelpTableHeading heading:
                    AddSpanning(row, new TextBlock
                    {
                        Text = heading.Text,
                        TextWrapping = TextWrapping.Wrap,
                        FontWeight = FontWeights.SemiBold,
                        Margin = new Thickness(0, row == 0 ? 0 : 12, 0, 0),
                    });
                    break;

                case HelpShortcutRow shortcut:
                    AddShortcutRow(row, shortcut);
                    break;
            }
        }
    }

    private void AddSpanning(int row, FrameworkElement element)
    {
        Grid.SetRow(element, row);
        Grid.SetColumnSpan(element, 2);
        TopicBodyGrid.Children.Add(element);
    }

    // The keys sit in a key-cap border on the control surface, the action beside them. A screen
    // reader gets the row as one item, "keys, action", from the key cell; the action cell is
    // left out of the tree so it isn't read a second time on its own.
    private void AddShortcutRow(int row, HelpShortcutRow shortcut)
    {
        var keys = new Border
        {
            Background = (Brush)Application.Current.Resources["AppControlBackgroundBrush"],
            BorderBrush = (Brush)Application.Current.Resources["AppControlBorderBrush"],
            BorderThickness = new Thickness(1),
            CornerRadius = new CornerRadius(4),
            Padding = new Thickness(8, 2, 8, 3),
            HorizontalAlignment = HorizontalAlignment.Left,
            VerticalAlignment = VerticalAlignment.Top,
            Child = new TextBlock { Text = shortcut.Keys, FontWeight = FontWeights.SemiBold },
        };
        AutomationProperties.SetName(keys.Child, string.Format(Strings.Get("HelpShortcutRowNameFormat"), shortcut.Keys, shortcut.Action));
        Grid.SetRow(keys, row);
        TopicBodyGrid.Children.Add(keys);

        var action = new TextBlock
        {
            Text = shortcut.Action,
            TextWrapping = TextWrapping.Wrap,
            VerticalAlignment = VerticalAlignment.Center,
        };
        AutomationProperties.SetAccessibilityView(action, AccessibilityView.Raw);
        Grid.SetRow(action, row);
        Grid.SetColumn(action, 1);
        TopicBodyGrid.Children.Add(action);
    }
}
