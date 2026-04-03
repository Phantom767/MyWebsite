using MyWebSite.Domain.Entities;

namespace MyWebSite.Models;

public class ServicesViewModel
{
        public IEnumerable<ServiceCategory>? ServiceCategories { get; set; }= new List<ServiceCategory>();
        public IEnumerable<Service> Services { get; set; }= new List<Service>();
}