using Bureau.Common.Help;

namespace Bureau.Common.Tests;

public class HelpBodyTests
{
    [Fact]
    public void Prose_BlankLinesSeparateParagraphs_SingleBreaksAreKept()
    {
        IReadOnlyList<HelpBlock> blocks = HelpBody.Parse("1. Select files.\r\n2. Right-click.\r\n\r\nA window opens.");

        Assert.Equal(
            [new HelpParagraph("1. Select files.\n2. Right-click."), new HelpParagraph("A window opens.")],
            blocks);
    }

    [Fact]
    public void Rows_TakeTheLineDirectlyAboveAsTheirHeading()
    {
        IReadOnlyList<HelpBlock> blocks = HelpBody.Parse(
            "In the editor\nF1 | Open Help\n\nWhile playing\nSpace | Pause or resume\nEsc | Stop");

        Assert.Equal(
            [
                new HelpTableHeading("In the editor"),
                new HelpShortcutRow("F1", "Open Help"),
                new HelpTableHeading("While playing"),
                new HelpShortcutRow("Space", "Pause or resume"),
                new HelpShortcutRow("Esc", "Stop"),
            ],
            blocks);
    }

    [Fact]
    public void Rows_WithABlankLineAbove_HaveNoHeading_AndTheProseStaysAParagraph()
    {
        IReadOnlyList<HelpBlock> blocks = HelpBody.Parse("Some intro.\n\nCtrl+Z | Undo");

        Assert.Equal([new HelpParagraph("Some intro."), new HelpShortcutRow("Ctrl+Z", "Undo")], blocks);
    }

    [Fact]
    public void OnlyTheLastLineAboveTheRows_IsTheHeading()
    {
        IReadOnlyList<HelpBlock> blocks = HelpBody.Parse("These work anywhere.\nIn the editor\nF1 | Open Help");

        Assert.Equal(
            [
                new HelpParagraph("These work anywhere."),
                new HelpTableHeading("In the editor"),
                new HelpShortcutRow("F1", "Open Help"),
            ],
            blocks);
    }

    [Fact]
    public void ARow_SplitsOnTheFirstSeparatorOnly()
    {
        IReadOnlyList<HelpBlock> blocks = HelpBody.Parse("Ctrl+K | Insert a | between words");

        Assert.Equal([new HelpShortcutRow("Ctrl+K", "Insert a | between words")], blocks);
    }

    [Theory]
    [InlineData("Use A|B to choose.")]
    [InlineData(" | starts with the separator")]
    public void ABarWithoutAKeyAndSpaces_StaysProse(string line)
    {
        IReadOnlyList<HelpBlock> blocks = HelpBody.Parse(line);

        Assert.Equal([new HelpParagraph(line.Trim())], blocks);
    }
}
