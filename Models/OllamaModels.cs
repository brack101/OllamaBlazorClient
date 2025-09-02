namespace OllamaBlazorClient.Models;

public class ChatRequest
{
    public string Model { get; set; } = string.Empty;
    public List<ChatMessage> Messages { get; set; } = new();
    public bool Stream { get; set; } = false;
}

public class ChatMessage
{
    public string Role { get; set; } = string.Empty;
    public string Content { get; set; } = string.Empty;
}

public class ChatResponse
{
    public ChatMessage Message { get; set; } = new();
    public bool Done { get; set; }
}

public class ModelsResponse
{
    public List<ModelInfo> Models { get; set; } = new();
}

public class ModelInfo
{
    public string Name { get; set; } = string.Empty;
    public DateTime ModifiedAt { get; set; }
    public long Size { get; set; }
}

public class PullRequest
{
    public string Name { get; set; } = string.Empty;
    public bool Stream { get; set; } = true;
}

public class PullResponse
{
    public string Status { get; set; } = string.Empty;
    public string Digest { get; set; } = string.Empty;
    public long Total { get; set; }
    public long Completed { get; set; }
}

public class DeleteRequest
{
    public string Name { get; set; } = string.Empty;
}

public class PopularModel
{
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string Tags { get; set; } = string.Empty;
    public bool IsInstalled { get; set; }
}