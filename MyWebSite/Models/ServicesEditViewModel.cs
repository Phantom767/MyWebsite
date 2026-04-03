using MyWebSite.Domain.Entities;

namespace MyWebSite.Models;

public class ServiceEditViewModel
{
    public Service Service { get; set; } = new();
    public IEnumerable<ServiceCategory> Categories { get; set; } = [];
}