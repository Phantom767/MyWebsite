using MyWebSite.Domain.Enums;

namespace MyWebSite.Domain.Entities;

public class ServiceCategory : EntityBase
{
    public string? Description { get; set; }
    public ServiceTypeEnum ServiceType { get; set; }
    public ICollection<Service>? Services { get; set; }
}