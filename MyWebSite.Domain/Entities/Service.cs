using MyWebSite.Domain.Enums;

namespace MyWebSite.Domain.Entities;

public class Service : EntityBase
{
    
    public string? DescriptionShort { get; set; }
    
    public string? Description { get; set; }
    
    public string? Photo { get; set; }
    
    public ServiceCategory? Category { get; set; }
    
    public ServiceTypeEnum ServiceType { get; set; }
    
    public Guid CategoryId { get; set; }
}