using Bureau.Common.Help;

namespace Bureau.Common.Tests;

public class HelpTopicsTests
{
    // MRT Core's GetString returns "" for a key it can't find, so the fake does the same.
    private static Func<string, string> Lookup(Dictionary<string, string> strings) =>
        key => strings.TryGetValue(key, out string? value) ? value : "";

    [Fact]
    public void Load_ReadsTitleAndBodyForEachKey_InTheOrderGiven()
    {
        var strings = new Dictionary<string, string>
        {
            ["HelpStartTitle"] = "Getting started",
            ["HelpStartBody"] = "Select files.",
            ["HelpKeysTitle"] = "Keyboard shortcuts",
            ["HelpKeysBody"] = "F1 opens Help.",
        };

        IReadOnlyList<HelpTopic> topics = HelpTopics.Load(Lookup(strings), ["HelpKeys", "HelpStart"]);

        Assert.Equal(
            [new HelpTopic("Keyboard shortcuts", "F1 opens Help."), new HelpTopic("Getting started", "Select files.")],
            topics);
    }

    [Theory]
    [InlineData("HelpStartTitle")]
    [InlineData("HelpStartBody")]
    public void Load_LeavesOutATopicWithAMissingString(string missingKey)
    {
        var strings = new Dictionary<string, string>
        {
            ["HelpStartTitle"] = "Getting started",
            ["HelpStartBody"] = "Select files.",
            ["HelpKeysTitle"] = "Keyboard shortcuts",
            ["HelpKeysBody"] = "F1 opens Help.",
        };
        strings.Remove(missingKey);

        IReadOnlyList<HelpTopic> topics = HelpTopics.Load(Lookup(strings), ["HelpStart", "HelpKeys"]);

        Assert.Equal([new HelpTopic("Keyboard shortcuts", "F1 opens Help.")], topics);
    }

    [Fact]
    public void Load_TreatsAWhitespaceOnlyStringAsMissing()
    {
        var strings = new Dictionary<string, string>
        {
            ["HelpStartTitle"] = "Getting started",
            ["HelpStartBody"] = "  \r\n",
        };

        Assert.Empty(HelpTopics.Load(Lookup(strings), ["HelpStart"]));
    }
}
