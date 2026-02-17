using NewsWebsite.Models;
using NewsWebsite.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddRazorPages();
builder.Services.AddHttpContextAccessor();

// LinkedIn OAuth configuration
builder.Services.Configure<LinkedInConfig>(builder.Configuration.GetSection(LinkedInConfig.SectionName));
builder.Services.AddHttpClient<LinkedInOAuthService>();

// Session to manage OAuth state (if needed in the future)
builder.Services.AddDistributedMemoryCache();
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(30);
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
});

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();

app.UseRouting();

app.UseSession();
app.UseAuthorization();

// API endpoint: avvia il flusso OAuth LinkedIn per condividere una news
app.MapGet("/api/linkedin/share/{newsId:int}", (int newsId, LinkedInOAuthService linkedInService) =>
{
    var authUrl = linkedInService.GetAuthorizationUrl(newsId.ToString());
    return Results.Redirect(authUrl);
});

app.MapStaticAssets();
app.MapRazorPages()
   .WithStaticAssets();

app.Run();
