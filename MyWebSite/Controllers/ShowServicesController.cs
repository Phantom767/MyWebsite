using Microsoft.AspNetCore.Mvc;
using MyWebSite.Domain.Entities;
using MyWebSite.Models;
using MyWebSite.Repositories;
using AutoMapper;

namespace MyWebSite.Controllers;

public class ShowServicesController(DataManager dataManager, IMapper mapper) : Controller
{
    public async Task<IActionResult> Index()
    {
        IEnumerable<Service> services = await dataManager.Services.GetServicesAsync() ?? [];
        return View(mapper.Map<IEnumerable<Service>, IEnumerable<ServiceDto>>(services));
    }

    public async Task<IActionResult> Show(Guid id)
    {
        var entity = await dataManager.Services.GetServiceByIdAsync(id);
        if (entity == null)            return NotFound();
        return View(mapper.Map<Service, ServiceDto>(entity));
    }
}