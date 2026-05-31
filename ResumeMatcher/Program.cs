using ServiceContracts;
using Services;
using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddControllersWithViews();
builder.Services.AddMemoryCache();

//add services into IoC container
builder.Services.AddSingleton<IResumeParserService, ResumeParserService>();
builder.Services.AddSingleton<ITextPreprocessorService, TextPreprocessorService>();
builder.Services.AddSingleton<ISemanticEmbeddingService, SemanticEmbeddingService>();
builder.Services.AddSingleton<IMatcherService, MatcherService>();
builder.Services.AddSingleton<IReportExportService, ReportExportService>();

var app = builder.Build();
if (app.Environment.IsDevelopment())
{
    app.UseDeveloperExceptionPage();
}

app.UseStaticFiles();
app.UseRouting();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Matcher}/{action=Index}/{id?}");

app.Run();
