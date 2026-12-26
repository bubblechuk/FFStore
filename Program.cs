using FFStore;
using FFStore.Components;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();
var datasetsPath = Path.Combine(builder.Environment.ContentRootPath, "Data", "locales");
var datasets = LocaleDatasetLoader.LoadFromDirectory(datasetsPath);

builder.Services.AddSingleton(datasets);
builder.Services.AddSingleton<MovieGenerator>();
var app = builder.Build();
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    app.UseHsts();
}

app.UseStaticFiles();
app.UseAntiforgery();

app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();
app.Run();