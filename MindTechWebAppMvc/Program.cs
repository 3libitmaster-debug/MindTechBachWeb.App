using Microsoft.AspNetCore.Builder;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using MindTechWebAppMvc.Models;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();
builder.Services.AddDbContext<MindTechSiteDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

builder = WebApplication.CreateBuilder(args);

// Add session services

// ÊÓÌíá ÇáÜ DbContext ãÚ ÅÚÏÇÏ ÇáÇÊÕÇá (ÇáÊÚÏíá ÍÓÈ äæÚ ŞÇÚÏÉ ÈíÇäÇÊß)
builder.Services.AddDbContext<MindTechSiteDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));
builder.Services.AddDistributedMemoryCache();
builder.Services.AddSession(options =>
{
    // ÊÍÏíÏ ãåáÉ ÇäÊåÇÁ ÇáÌáÓÉ Åáì 30 ÏŞíŞÉ (íãßäß ÊÚÏíá ÇáŞíãÉ ÈÍÓÈ ÇáÍÇÌÉ)
    options.IdleTimeout = TimeSpan.FromMinutes(30);
    // ÌÚá ÇáßæßíÒ ÛíÑ ŞÇÈáÉ ááæÕæá ãä ÌÇİÇÓßÑÈÊ áÊÚÒíÒ ÇáÃãÇä
    options.Cookie.HttpOnly = true;
    // ÌÚá ÇáßæßíÒ ÃÓÇÓíÉ¡ ÈÍíË ÊõÓÊÎÏã ÍÊì áæ áã íõæÇİŞ ÇáãÓÊÎÏã Úáì ÇáßæßíÒ
    options.Cookie.IsEssential = true;
});

// ÅÖÇİÉ ÇáÎÏãÇÊ ÇáÃÎÑì (ãËáÇğ: Controllers with Views)
builder.Services.AddControllersWithViews();

var app = builder.Build();

// Êßæíä ÓíÑ ÇáÚãá İí ÇáÊØÈíŞ
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

// ÇÓÊÎÏÇã ÇáÌáÓÉ íÌÈ Ãä íÊã ŞÈá ÇÓÊÎÏÇã Authorization Ãæ Endpoints
app.UseSession();

app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Main}/{action=Login}/{id?}");

app.Run();
