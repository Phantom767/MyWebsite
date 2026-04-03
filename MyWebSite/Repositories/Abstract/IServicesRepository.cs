using MyWebSite.Domain.Entities;

namespace MyWebSite.Repositories.Abstract;

public interface IServicesRepository
{
    Task<IEnumerable<Service>> GetServicesAsync();
    Task<Service?> GetServiceByIdAsync(Guid id);
    Task SaveServiceAsync(Service service);
    Task DeleteServiceAsync(Guid id);
}