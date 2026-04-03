using MyWebSite.Domain.Enums;

namespace MyWebSite.Models;

public class ServiceDto
{
    public Guid Id { get; set; }
    public string? CategoryName { get; set; }
    public string? Name { get; set; }
    public string? DescriptionShort { get; set; }
    public string? Description { get; set; }
    public string? Photo { get; set; }
    public ServiceTypeEnum Type { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
}