using System.Collections.ObjectModel;

namespace Bureau.Common.Messages;

// The bar's row list, kept apart from the control so it can be tested without a XAML runtime.
internal sealed class MessageRows
{
    public ObservableCollection<Message> Items { get; } = [];

    // A replacement takes the old row's place rather than moving to the end, so rows the user
    // is reading don't jump.
    public void Show(Message message)
    {
        int index = IndexOf(message.Key);
        if (index >= 0)
        {
            Items[index] = message;
        }
        else
        {
            Items.Add(message);
        }
    }

    public void Close(string key)
    {
        int index = IndexOf(key);
        if (index >= 0)
        {
            Items.RemoveAt(index);
        }
    }

    private int IndexOf(string key)
    {
        for (int i = 0; i < Items.Count; i++)
        {
            if (Items[i].Key == key)
            {
                return i;
            }
        }

        return -1;
    }
}
