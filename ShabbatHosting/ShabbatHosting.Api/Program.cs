using BLL.Services;
using BLL.Services.Interfaces;
using BLL.Mapping;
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
    options => options.UseSqlServer(
    builder.Configuration.GetConnectionString("SqlConnection")));

//===============DAL====================
builder.Services.AddScoped<IOccasionsRepository, OccasionsRepository>();
builder.Services.AddScoped<IOffersRepository, OffersRepository>();
builder.Services.AddScoped<IRequestsRepository, RequestsRepository>();
builder.Services.AddScoped<ICityRepository, CityRepository>();
builder.Services.AddScoped<ILanguageRepository, LanguageRepository>();
builder.Services.AddScoped<IProfileTypeRepository, ProfileTypeRepository>();
builder.Services.AddScoped<IUserRepository, UserRepository>();
builder.Services.AddScoped<IUserLanguageRepository, UserLanguageRepository>();
builder.Services.AddScoped<IUserPreferredProfileTypeRepository, UserPreferredProfileTypeRepository>();
builder.Services.AddScoped<IFeedbackRepository, FeedbackRepository>();

//===============BLL====================
builder.Services.AddAutoMapper(cfg => { }, typeof(MappingProfile));
builder.Services.AddScoped<IOccasionsService, OccasionsService>();
builder.Services.AddScoped<IOffersService, OffersService>();
builder.Services.AddScoped<IRequestsService, RequestsService>();
builder.Services.AddScoped<ICityService, CityService>();
builder.Services.AddScoped<ILanguageService, LanguageService>();
builder.Services.AddScoped<IProfileTypeService, ProfileTypeService>();
builder.Services.AddScoped<IUserService, UserService>();
builder.Services.AddScoped<IUserLanguageService, UserLanguageService>();
builder.Services.AddScoped<IUserPreferredProfileTypeService, UserPreferredProfileTypeService>();
builder.Services.AddScoped<IFeedbackService, FeedbackService>();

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