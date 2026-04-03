using System.Text.Json;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MyWebSite.Models;
using MyWebSite.Repositories;

namespace MyWebSite.Controllers.Admin;

[Authorize(Roles = "admin")]
public partial class AdminController(DataManager dataManager, IWebHostEnvironment env, ILogger<AdminController> logger) : Controller
{
    [HttpGet]
    public async Task<IActionResult> Index()
    {
        var model = new ServicesViewModel
        {
            ServiceCategories = await dataManager.ServiceCategories.GetServiceCategoriesAsync(),
            Services = await dataManager.Services.GetServicesAsync()
        };
        return View(model);
    }

    private async Task SaveImg(IFormFile titleImageFile)
    {
        string wwwPath = env.WebRootPath;
        string imagesDir = Path.Combine(wwwPath, "images");

        if (!Directory.Exists(imagesDir))
            Directory.CreateDirectory(imagesDir);

        string filePath = Path.Combine(imagesDir, titleImageFile.FileName);

        await using var stream = new FileStream(filePath, FileMode.Create);
        await titleImageFile.CopyToAsync(stream);
    }

    [HttpPost]
    public async Task<string> SaveEditorImg()
    {
        IFormFile img = Request.Form.Files[0];
        await SaveImg(img);
        
        return JsonSerializer.Serialize(new { location = $"/images/{img.FileName}" });
    }
}