using MyWebSite.Domain.Entities;

namespace MyWebSite.Repositories.Abstract;

public interface IServiceCategoriesRepository
{
    Task<IEnumerable<ServiceCategory>?> GetServiceCategoriesAsync();
    Task<ServiceCategory?> GetCategoryByIdAsync(Guid id);
    Task SaveCategoryAsync(ServiceCategory category);

    Task DeleteCategoryAsync(Guid id);
}