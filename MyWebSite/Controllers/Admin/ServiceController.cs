using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MyWebSite.Domain.Entities;
using MyWebSite.Models;

namespace MyWebSite.Controllers.Admin;

public partial class AdminController
{
    [HttpGet]
    public async Task<IActionResult> EditAsync(Guid id)
    {
        var model = new ServiceEditViewModel
        {
            Service = await dataManager.Services.GetServiceByIdAsync(id) ?? new Service(),
            Categories = await dataManager.ServiceCategories
                .GetServiceCategoriesAsync() ?? []
        };
        return View(model);
    }

    [HttpPost]
    public async Task<IActionResult> EditAsync(Service service, IFormFile? titleImageFile)
    {
        if (ModelState.IsValid)
        {
            try
            {
                if (titleImageFile != null)
                {
                    service.Photo = titleImageFile.FileName;
                    await SaveImg(titleImageFile);
                }
                await dataManager.Services.SaveServiceAsync(service);

                return RedirectToAction("Index");
            }
            catch (DbUpdateConcurrencyException)
            {
                ModelState.AddModelError(string.Empty, "Запись не найдена или была изменена. Попробуйте обновить список.");
                return View(service);
            }
        }
        return View(service);

    }

    [HttpPost]
    public async Task<IActionResult> ServicesDelete(Guid id)
    {
        await dataManager.Services.DeleteServiceAsync(id);
        return RedirectToAction("Index");
    }
}