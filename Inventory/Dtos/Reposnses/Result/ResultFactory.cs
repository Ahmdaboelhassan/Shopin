namespace Inventory.Dtos.Reposnses.Result;

static class ResultFactory {
    public static Result<TResult> Success<TResult>(TResult data, string msg = "")
    {
        var result = new Result<TResult>
        {
            IsSuccess = true,
            Data = data,
        };

        if (!string.IsNullOrEmpty(msg))
        {
            result.Messages = new List<Message>
            {
                new Message
                {
                    Title = nameof(MessageType.Success),
                    Content = msg,
                    Type = MessageType.Success
                }
            };
        }

        return result;
    }

    public static Result<TResult> Failure<TResult>(string msg = "")
    {
        return  new Result<TResult>
        {
            IsSuccess = true,
            Messages = new List<Message>
            {
                new Message
                {
                    Title = nameof(MessageType.Error),
                    Content = msg,
                    Type = MessageType.Error
                }
            }
        };
    }
}