using System.ComponentModel;
using System.Diagnostics;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Media;
using Microsoft.UI.Xaml.Media.Imaging;
using Windows.ApplicationModel.DataTransfer;
using Windows.System;

namespace Bureau.Common.About;

public sealed record BureauAppRow(string Name, string Blurb, ImageSource Icon, Uri StoreUri);

/// <summary>
/// The About dialog every Bureau app shares: version, cross-promotion, diagnostics, and a slot
/// for the app's own third-party notices. Set XamlRoot before ShowAsync, as for any ContentDialog.
/// </summary>
public sealed partial class AboutDialog : ContentDialog
{
    private string _productName = "";

    /// <summary>Product name as shown in the Store, e.g. "ClickTo: PDF". Not localized.</summary>
    public string ProductName
    {
        get => _productName;
        set
        {
            _productName = value;
            Title = string.Format(Strings.Get("AboutDialogTitleFormat"), value);
            ProductNameText.Text = value;
        }
    }

    /// <summary>One line saying what the app does, already localized by the app.</summary>
    public string Description
    {
        get => DescriptionText.Text;
        set => DescriptionText.Text = value;
    }

    /// <summary>The app's own log folder; each app keeps its own AppLog.</summary>
    public string LogDirectoryPath { get; set; } = "";

    /// <summary>The app's third-party attributions and licence text, shown last.</summary>
    public object? ThirdPartyNotices
    {
        get => ThirdPartyPresenter.Content;
        set => ThirdPartyPresenter.Content = value;
    }

    public AboutDialog()
    {
        InitializeComponent();
        VersionText.Text = string.Format(Strings.Get("VersionFormat"), AppVersion.Current);

        IReadOnlyList<BureauAppRow> rows = BureauApps.Others()
            .Select(app => new BureauAppRow(
                Strings.Get(app.NameKey),
                Strings.Get(app.BlurbKey),
                new BitmapImage(new Uri($"ms-appx:///Bureau.Common/Assets/AppIcons/{app.IconFileName}")),
                app.StoreUri))
            .ToArray();
        BureauAppsList.ItemsSource = rows;
        BureauAppsPanel.Visibility = rows.Count > 0 ? Visibility.Visible : Visibility.Collapsed;
    }

    private async void BureauAppRow_Click(object sender, RoutedEventArgs e)
    {
        var row = (BureauAppRow)((FrameworkElement)sender).DataContext;
        await Launcher.LaunchUriAsync(row.StoreUri);
    }

    private string DiagnosticInfo() =>
        ProblemReport.DiagnosticInfo(ProductName, AppVersion.Current, Environment.OSVersion.Version);

    private void CopyDiagnosticInfoButton_Click(object sender, RoutedEventArgs e)
    {
        var package = new DataPackage();
        package.SetText(DiagnosticInfo());
        Clipboard.SetContent(package);
    }

    private void OpenLogsFolderButton_Click(object sender, RoutedEventArgs e)
    {
        try
        {
            Directory.CreateDirectory(LogDirectoryPath);
            Process.Start(new ProcessStartInfo(LogDirectoryPath) { UseShellExecute = true });
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or Win32Exception)
        {
            // Best-effort — nothing useful to recover into if Explorer itself won't launch.
        }
    }

    private async void ReportProblemButton_Click(object sender, RoutedEventArgs e)
    {
        string subject = string.Format(Strings.Get("ReportProblemMailSubjectFormat"), ProductName, AppVersion.Current);
        string body = string.Join("\r\n",
            Strings.Get("ReportProblemMailPrompt"),
            "",
            "",
            "---",
            DiagnosticInfo(),
            "",
            Strings.Get("ReportProblemMailLogHint"));

        await Launcher.LaunchUriAsync(ProblemReport.MailUri(subject, body));
    }
}
