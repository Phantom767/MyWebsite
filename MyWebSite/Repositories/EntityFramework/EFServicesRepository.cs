using Microsoft.EntityFrameworkCore;
using MyWebSite.Domain.Entities;
using MyWebSite.Persistence;
using MyWebSite.Repositories.Abstract;

namespace MyWebSite.Repositories.EntityFramework;

public class EfServicesRepository(AppDbContext context) : IServicesRepository
{
    public async Task<IEnumerable<Service>> GetServicesAsync()
    {
        return await (context.Service
            .Include(s => s.Category) ?? throw new InvalidOperationException())
            .ToListAsync();
    }

    public async Task<Service?> GetServiceByIdAsync(Guid id)
    {
        return await (context.Service ?? throw new InvalidOperationException()).FirstOrDefaultAsync(x => x.Id == id);
    }
    
    public async Task SaveServiceAsync(Service service)
    {
        if (service.Id == Guid.Empty)
        {
            service.Id = Guid.NewGuid();
            service.CreatedAt = DateTime.UtcNow;
            context.Service.Add(service);
        }
        else
        {
            service.UpdatedAt = DateTime.UtcNow;
            context.Service.Update(service);
        }
        await context.SaveChangesAsync();
    }

    public async Task DeleteServiceAsync(Guid id)
    {
        var service = await context.Service.FindAsync(id);
        if (service == null)
            throw new KeyNotFoundException($"Service with id '{id}' not found");
        context.Service.Remove(service);
        await context.SaveChangesAsync();
    }
}