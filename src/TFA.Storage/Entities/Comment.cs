namespace TFA.Storage.Entities;

public class Comment
{
    public Guid CommentId { get; set; }

    public DateTimeOffset CreatedAt { get; set; }

    public DateTimeOffset? UpdatedAt { get; set; }

    public string Text { get; set; } = string.Empty;

    public User? Author { get; set; }

    public Topic? Topic { get; set; }
}
