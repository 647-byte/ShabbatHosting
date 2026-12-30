using BLL.Mapping;
using BLL.Services;
using BLL.Services.Interfaces;
using DAL;
using DAL.Repositories;
using DAL.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;
using System.Text.Json.Serialization;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers()
    .AddJsonOptions(o => o.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter()));
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
//==========sql server==============
builder.Services.AddDbContext<ShabbatHostingDbContext>(
    options =>options.UseSqlServer(
    builder.Configuration.GetConnectionString("SqlConnection")));
//===============DAL====================
builder.Services.AddScoped<IOccasionsRepository, OccasionsRepository>();
builder.Services.AddScoped<IOffersRepository, OffersRepository>();
builder.Services.AddScoped<IRequestsRepository, RequestsRepository>();
//===============BLL====================
builder.Services.AddAutoMapper(cfg => { }, typeof(MappingProfile));
builder.Services.AddScoped<IOccasionsService, OccasionsService>();
builder.Services.AddScoped<IOffersService, OffersService>();
builder.Services.AddScoped<IRequestsService, RequestsService>();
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
