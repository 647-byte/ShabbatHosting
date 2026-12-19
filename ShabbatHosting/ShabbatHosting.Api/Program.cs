using BLL.Services;
using BLL.Services.Interfaces;
using DAL;
using DAL.Repositories;
using DAL.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
//==========sql server==============
builder.Services.AddDbContext<ShabbatHostingDbContext>(
    options =>options.UseSqlServer(
    builder.Configuration.GetConnectionString("SqlConnection")));

//========== Repositories + Services ==============
builder.Services.AddScoped<IUserRepository, UserRepository>();
builder.Services.AddScoped<IUserService, UserService>();

builder.Services.AddScoped<IUserLanguageRepository, UserLanguageRepository>();
builder.Services.AddScoped<IUserLanguageService, UserLanguageService>();

builder.Services.AddScoped<IUserPreferredProfileTypeRepository, UserPreferredProfileTypeRepository>();
builder.Services.AddScoped<IUserPreferredProfileTypeService, UserPreferredProfileTypeService>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
