namespace TFA.Storage.Entities;

public class User
{
    public Guid UserId { get; set; }

    public string Login { get; set; } = string.Empty;

    public ICollection<Topic> Topics { get; set; } = [];

    public ICollection<Comment> Comments { get; set; } = [];
}
