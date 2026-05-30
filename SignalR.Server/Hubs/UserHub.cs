using Microsoft.AspNetCore.SignalR;

public class UserHub : Hub
{
    private readonly ILogger<UserHub> _logger;

    public UserHub(ILogger<UserHub> logger)
    {
        _logger = logger;
    }
}