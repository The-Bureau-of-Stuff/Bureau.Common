using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Input;
using Windows.System;

namespace Bureau.Common.Help;

public static class HelpKey
{
    /// <summary>
    /// Makes F1 anywhere inside <paramref name="root"/> call <paramref name="showHelp"/>. Attach it
    /// to the main window's root only: a window that must not be interrupted (Slideshow's
    /// fullscreen player) simply doesn't get one.
    /// </summary>
    public static void Attach(UIElement root, Action showHelp)
    {
        var accelerator = new KeyboardAccelerator { Key = VirtualKey.F1 };
        accelerator.Invoked += (_, args) =>
        {
            args.Handled = true;
            showHelp();
        };
        root.KeyboardAccelerators.Add(accelerator);

        // Otherwise WinUI pops an automatic "F1" tooltip over the root's content, as it did with
        // "Esc" over the Help window's topics (2026-10-31).
        root.KeyboardAcceleratorPlacementMode = KeyboardAcceleratorPlacementMode.Hidden;
    }
}
