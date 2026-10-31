namespace Bureau.Common.Help;

/// <summary>One page of an app's Help: the title shown in the topic list, and the text.</summary>
public sealed record HelpTopic(string Title, string Body);

public static class HelpTopics
{
    /// <summary>
    /// Reads each topic's title from "{key}Title" and its text from "{key}Body", in the order
    /// given. Pass the app's own lookup, typically a parameterless ResourceLoader's GetString.
    /// </summary>
    // A topic with either string missing is left out rather than shown as a blank page: in a
    // language translated only in part, a gap in the list is better than an empty one. Each app
    // keeps a test that every key it asks for is in its resw, so a typo can't hide here.
    public static IReadOnlyList<HelpTopic> Load(Func<string, string> getString, IEnumerable<string> topicKeys)
    {
        var topics = new List<HelpTopic>();
        foreach (string key in topicKeys)
        {
            string title = getString(key + "Title");
            string body = getString(key + "Body");
            if (!string.IsNullOrWhiteSpace(title) && !string.IsNullOrWhiteSpace(body))
            {
                topics.Add(new HelpTopic(title, body));
            }
        }

        return topics;
    }
}
