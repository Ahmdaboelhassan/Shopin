namespace Inventory.Dtos.Reposnses.Result;

public partial class Message
{
    public string Title { get; set; } = string.Empty;
    public string Content { get; set; } = string.Empty;
    public MessageType Type { get; set; } = MessageType.None;
}