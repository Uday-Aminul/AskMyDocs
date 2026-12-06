using backend.Data;
using backend.Mappings;
using backend.Repositories.DocumentRepository;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.FileProviders;
using Swashbuckle.AspNetCore.SwaggerGen;

var builder = WebApplication.CreateBuilder(args);

//Services
builder.Services.AddDbContext<AskMyDocsDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("AskMyDocsConnectionString")));



builder.Services.AddControllers();
builder.Services.AddHttpContextAccessor();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddSwaggerGen();

builder.Services.AddScoped<IDocumentRepository, DocumentRepository>();

builder.Services.AddAutoMapper(typeof(AutoMapperProfiles));

//Middlewares
var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.UseStaticFiles(new StaticFileOptions()
{
    FileProvider = new PhysicalFileProvider(Path.Combine(builder.Environment.ContentRootPath, "Documents")),
    RequestPath = "/Documents"
});

app.MapControllers();

app.Run();
