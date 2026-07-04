namespace TFA.Storage.Entities;

public class Topic
{
    public Guid TopicId { get; set; }

    public DateTimeOffset CreatedAt { get; set; }

    public DateTimeOffset? UpdatedAt { get; set; }

    public string Title { get; set; } = string.Empty;

    public User? Author { get; set; }

    public Forum? Forum { get; set; }

    public ICollection<Comment> Comments { get; set; } = [];
}
