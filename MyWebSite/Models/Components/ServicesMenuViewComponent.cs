using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using MyWebSite.Repositories;

namespace MyWebSite.Models.Components;

public class ServicesMenuViewComponent(DataManager dataManager, IMapper mapper) : ViewComponent
{
    public async Task<IViewComponentResult> InvokeAsync()
        {
            var list = await dataManager.Services.GetServicesAsync();

            return await Task.FromResult((IViewComponentResult) View ("Default", mapper.Map<List<ServiceDto>>(list)));
        }
}