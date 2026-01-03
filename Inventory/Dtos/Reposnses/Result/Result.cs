
namespace Inventory.Dtos.Reposnses.Result;

public partial class Result<TResult>
{
    public bool IsSuccess { get; set; } = true;
    public IEnumerable<Message> Messages { get; set; } = new HashSet<Message>();
    public TResult? Data { get; set; }
}
