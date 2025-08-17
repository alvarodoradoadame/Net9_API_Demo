using System.Reflection;
using Interview_API.Data;
using Interview_API.Middleware;
using Interview_API.Services.Implementation;
using Interview_API.Services.Interface;
using Microsoft.EntityFrameworkCore;
using Microsoft.OpenApi.Models;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();

builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new OpenApiInfo()
    {
        Version = "v1",
        Title = "Interview API",
        Description = "Interview API for testing",
        TermsOfService = new Uri("https://localhost"),
        Contact = new OpenApiContact
        {
            Name = "Example Contact",
            Url = new Uri("https://example.com/contact")
        },
        License = new OpenApiLicense
        {
            Name = "Use under MIT License",
            Url = new Uri("https://opensource.org/licenses/MIT")
        }
    });
    options.EnableAnnotations(); //For attribute annotations
    
    var xmlFile = $"{Assembly.GetExecutingAssembly().GetName().Name}.xml"; //For XML annotations in code
    var xmlPath = Path.Combine(AppContext.BaseDirectory, xmlFile);
    options.IncludeXmlComments(xmlPath);
});

//DB Context
builder.Services.AddDbContext<AppDbContext>(options =>
{
    options.UseInMemoryDatabase("Interview_API_DB");
});

builder.Services.AddScoped<IProductService, ProductService>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(options =>
    {
        options.SwaggerEndpoint("/swagger/v1/swagger.json", "Interview API");
        options.RoutePrefix = string.Empty;
    });
}

//Custom Middleware
app.UseMiddleware<ExceptionMiddleware>();

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();