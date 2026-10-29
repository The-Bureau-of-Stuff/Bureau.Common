using Bureau.Common.Messages;

namespace Bureau.Common.Tests;

public class MessageRowsTests
{
    private static Message Row(string key, string text, MessageSeverity severity = MessageSeverity.Info) =>
        new(key, severity, text, []);

    private static string[] Texts(MessageRows rows) => rows.Items.Select(row => row.Text).ToArray();

    [Fact]
    public void Show_WithNewKeys_AddsOneRowEachInOrder()
    {
        var rows = new MessageRows();

        rows.Show(Row("skipped", "2 items skipped"));
        rows.Show(Row("error", "Couldn't save"));

        Assert.Equal(["2 items skipped", "Couldn't save"], Texts(rows));
    }

    [Fact]
    public void Show_WithAKeyAlreadyShowing_ReplacesThatRowInPlace()
    {
        var rows = new MessageRows();
        rows.Show(Row("error", "First error", MessageSeverity.Error));
        rows.Show(Row("saved", "Saved", MessageSeverity.Success));

        rows.Show(Row("error", "Second error", MessageSeverity.Error));

        Assert.Equal(["Second error", "Saved"], Texts(rows));
    }

    [Fact]
    public void Close_RemovesOnlyTheRowWithThatKey()
    {
        var rows = new MessageRows();
        rows.Show(Row("skipped", "Skipped"));
        rows.Show(Row("saved", "Saved"));
        rows.Show(Row("copied", "Copied"));

        rows.Close("saved");

        Assert.Equal(["Skipped", "Copied"], Texts(rows));
    }

    [Fact]
    public void Close_WithAKeyNotShowing_ChangesNothing()
    {
        var rows = new MessageRows();
        rows.Show(Row("saved", "Saved"));

        rows.Close("error");

        Assert.Equal(["Saved"], Texts(rows));
    }

    [Fact]
    public void Show_AfterClose_AddsTheKeyBackAtTheEnd()
    {
        var rows = new MessageRows();
        rows.Show(Row("error", "Old error"));
        rows.Show(Row("saved", "Saved"));
        rows.Close("error");

        rows.Show(Row("error", "New error"));

        Assert.Equal(["Saved", "New error"], Texts(rows));
    }
}
