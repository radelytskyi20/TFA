namespace TFA.Storage.Entities;

public class Forum
{
    public Guid ForumId { get; set; }

    public string Title { get; set; } = string.Empty;

    public ICollection<Topic> Topics { get; set; } = [];
}
