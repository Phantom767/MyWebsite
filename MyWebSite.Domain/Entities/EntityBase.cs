namespace MyWebSite.Domain.Entities;

public abstract class EntityBase
{
    public Guid Id { get; set; }

    public string? Name { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public DateTime UpdatedAt { get; set; }

}