namespace Bureau.Common.Messages;

public enum MessageSeverity
{
    Error,
    Warning,
    Success,
    Info,
}

/// <summary>A button on a message row. Pressing it leaves the row open.</summary>
public sealed record MessageAction(string Label, Action Invoke);

/// <summary>
/// One row of the <see cref="MessageBar"/>. Key names the kind of message ("saved", "error"):
/// showing a message whose key is already showing replaces that row.
/// </summary>
public sealed record Message(string Key, MessageSeverity Severity, string Text, IReadOnlyList<MessageAction> Actions);
