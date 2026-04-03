using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MyWebSite.Domain.Entities;

namespace MyWebSite.Controllers.Admin;

public partial class AdminController
{
    [HttpGet]
    public async Task<IActionResult> EditCategory(Guid id)
    {
        if (id != Guid.Empty)
        {
            var serviceCategory = await dataManager.ServiceCategories.GetCategoryByIdAsync(id);
            return View(serviceCategory);
        }

        return View(new ServiceCategory());
    }

    [HttpPost]
    public async Task<IActionResult> EditCategory(ServiceCategory serviceCategory)
    {
        if (!ModelState.IsValid) return View(serviceCategory);

        try
        {
            await dataManager.ServiceCategories.SaveCategoryAsync(serviceCategory);
            logger.LogInformation($"Категория услуг сохранена: {serviceCategory.Name} (ID: {serviceCategory.Id})");

            return RedirectToAction("Index");
        }
        catch (DbUpdateConcurrencyException)
        {
            // Эта ошибка вылетит, если кто-то удалил категорию, пока вы её редактировали
            ModelState.AddModelError(string.Empty, "Запись не найдена в базе данных.");
            return View(serviceCategory);
        }
    }

    [HttpPost]
    public async Task<IActionResult> CategoryDelete(Guid id)
    {
        await dataManager.ServiceCategories.DeleteCategoryAsync(id);
        logger.LogInformation("Категория услуг удалена (ID: {CategoryId})", id);
        return RedirectToAction("Index");
    }
}