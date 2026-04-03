using Microsoft.EntityFrameworkCore;
using MyWebSite.Domain.Entities;
using MyWebSite.Persistence;
using MyWebSite.Repositories.Abstract;

namespace MyWebSite.Repositories.EntityFramework;

public class EfServiceCategoriesRepository(AppDbContext context) : IServiceCategoriesRepository
{
    public async Task<IEnumerable<ServiceCategory>?> GetServiceCategoriesAsync()
    {
        var result = await context.ServiceCategories
            .Include(x => x.Services)
            .ToListAsync();

        return result.Count == 0 ? null : result;
    }
    
    public async Task<ServiceCategory?> GetCategoryByIdAsync(Guid id)
    {
        return await (context.ServiceCategories ?? throw new InvalidOperationException()).FirstOrDefaultAsync(
            x => x.Id == id);
    }

    public async Task SaveCategoryAsync(ServiceCategory category)
    {
        if (category.Id == Guid.Empty)
        {
            category.Id = Guid.NewGuid();
            category.CreatedAt = DateTime.UtcNow;
            context.ServiceCategories.Add(category);
        }
        else
        {
            category.UpdatedAt = DateTime.UtcNow;
            context.ServiceCategories.Update(category);
        }
        await context.SaveChangesAsync();
    }

    public async Task DeleteCategoryAsync(Guid id)
    {
        var entity = await context.ServiceCategories.FindAsync(id);
        if (entity == null)
            throw new KeyNotFoundException($"Service category with id '{id}' not found");
        context.ServiceCategories.Remove(entity);
        await context.SaveChangesAsync();
    }
}