using EvidenceRelationship.API.Data;
using EvidenceRelationship.API.Repositories;
using EvidenceRelationship.API.Services;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();
builder.Services.AddDbContext<EvidenceDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("EvidenceGraphConnection")));
builder.Services.AddScoped<ICaseRepository, CaseRepository>();
builder.Services.AddScoped<IRuleBasedRelationshipAnalyzer, RuleBasedRelationshipAnalyzer>();
builder.Services.AddScoped<IAIRelationshipAnalyzer, AIRelationshipAnalyzer>();
builder.Services.AddScoped<IRelationshipMerger, RelationshipMerger>();
builder.Services.AddScoped<IInvestigationAnalysisService, InvestigationAnalysisService>();
builder.Services.AddScoped<GraphService>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting();

app.UseAuthorization();

app.MapStaticAssets();
app.MapControllers();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();


app.Run();
