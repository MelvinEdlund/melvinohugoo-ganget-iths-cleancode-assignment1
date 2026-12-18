using CrmApp;
using CrmApp.Components;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddSingleton<IPricingRule, StandardPricingRule>();
builder.Services.AddSingleton<IPricingRule, PremiumPricingRule>();
builder.Services.AddSingleton<IPricingRule, VipPricingRule>();
builder.Services.AddSingleton<IPricingRule, StudentPricingRule>();
builder.Services.AddSingleton<PricingCalculator>();
builder.Services.AddSingleton<ICrmRepository>(_ => new InMemoryCrmRepository(Store.Customers, Store.Notes));
builder.Services.AddScoped<CrmService>();

builder.Services.AddScoped<ICrmService>(
    sp => sp.GetRequiredService<CrmService>());

builder.Services.AddScoped<INoteService>(
    sp => sp.GetRequiredService<CrmService>());
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
}
app.UseStatusCodePagesWithReExecute("/not-found", createScopeForStatusCodePages: true);
app.UseAntiforgery();

app.MapStaticAssets();
app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.Run();
