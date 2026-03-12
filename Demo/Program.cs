using Demo.BL.AutoMapperConfiguration;
using Demo.BL.Services;
using Demo.Domain.Interfaces;
using Demo.Infrastructure;
using Demo.Infrastructure.Repo;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// ----------------------------
// 1️⃣ DbContext
// ----------------------------
builder.Services.AddDbContext<DemoDBContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// ----------------------------
// 2️⃣ Generic Repository & Services
// ----------------------------
builder.Services.AddScoped(typeof(IGenericRepository<>), typeof(GenericRepository<>));
builder.Services.AddScoped<PropertyBL>();
builder.Services.AddScoped<PropertyTypeBL>();


// ----------------------------
// 3️⃣ AutoMapper
// ----------------------------
builder.Services.AddAutoMapper(cfg =>
{
    cfg.AddProfile<mappingProfiles>();
});

// ----------------------------
// 4️⃣ Controllers
// ----------------------------
builder.Services.AddControllers();

// ----------------------------
// 5️⃣ Swagger / OpenAPI
// ----------------------------
builder.Services.AddSwaggerGen();

builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll",
        p => p.AllowAnyOrigin()
              .AllowAnyHeader()
              .AllowAnyMethod());
});

var app = builder.Build();


app.UseCors("AllowAll");
// ----------------------------
// 6️⃣ Apply pending migrations
// ----------------------------
using (var scope = app.Services.CreateScope())
{
    var dbContext = scope.ServiceProvider.GetRequiredService<DemoDBContext>();
    dbContext.Database.Migrate();
}

// ----------------------------
// 7️⃣ Configure middleware
// ----------------------------
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();            // ⚡ Enable Swagger JSON
    app.UseSwaggerUI(c =>        // ⚡ Enable Swagger UI
    {
        c.SwaggerEndpoint("/swagger/v1/swagger.json", "Demo API V1");
        c.RoutePrefix = string.Empty; // Swagger at root: https://localhost:5001/
    });
}

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();
app.Run();