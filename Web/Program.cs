using GorevTakipKonsol.Servisler;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews();

string veriDosyasi = Path.Combine(
    builder.Environment.ContentRootPath,
    "Veriler",
    "web-verileri.json");

builder.Services.AddSingleton<ProjeYonetimi>(
    _ => new ProjeYonetimi(veriDosyasi));

var app = builder.Build();

app.UseStaticFiles();

app.UseRouting();

app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();