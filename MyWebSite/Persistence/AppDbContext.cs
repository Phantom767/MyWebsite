using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using MyWebSite.Domain.Entities;

namespace MyWebSite.Persistence;

public class AppDbContext(DbContextOptions<AppDbContext> options) : IdentityDbContext<IdentityUser>(options)
{
    public DbSet<ServiceCategory> ServiceCategories { get; set; }
    public DbSet<Service> Service { get; set; }

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        string adminName = "admin";
        string roleAdminId = "407BF8AF-8CE1-45E1-9F2A-2270E884ED28";
        string userAdminId = "43307107-3843-4EF9-8934-51770755F545";

        //Добавляем роль администратора сайта
        builder.Entity<IdentityRole>().HasData(new IdentityRole()
        {
            Id = roleAdminId,
            Name = adminName,
            NormalizedName = adminName.ToUpper()
        });
        
        //Добавляем нового IdentityUser в качестве администратора сайта
        builder.Entity<IdentityUser>().HasData(new IdentityUser()
        {
            Id = userAdminId,
            UserName = adminName,
            NormalizedUserName = adminName. ToUpper(),
            Email = "admin@admin.com",
            NormalizedEmail = "admin@admin.com",
            EmailConfirmed = true,
            PasswordHash = new PasswordHasher<IdentityUser>().HashPassword(new IdentityUser(), adminName),
            SecurityStamp = string.Empty,
            PhoneNumberConfirmed = true
        });

        //Определяем админа в соответствующую роль
        builder.Entity<IdentityUserRole<string>>().HasData(new IdentityUserRole<string>()
        {
            RoleId = roleAdminId,
            UserId = userAdminId
        });
    }
}