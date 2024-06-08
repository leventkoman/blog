using Blog.Business.Mapping;
using Blog.Business.Services.Abstract;
using Blog.Business.Services.Concrete;
using Microsoft.EntityFrameworkCore;
using Blog.DataAccess;
using Blog.DataAccess.Repositories;
using Blog.Entities.Entities;
using Blog.Business.Helpers;
using Blog.WebAPI.Extentions;
using NLog;
using Blog.Business.Contracts;
using Microsoft.AspNetCore.Mvc;
using Blog.Business.ActionFilters;

var builder = WebApplication.CreateBuilder(args);

LogManager.Setup().LoadConfigurationFromFile(String.Concat(Directory.GetCurrentDirectory(), "/nlog.config"));
// Add services to the container.

builder.Services.AddControllers(config => {
    config.RespectBrowserAcceptHeader = true;
    config.ReturnHttpNotAcceptable = true;
})
.AddXmlDataContractSerializerFormatters();

builder.Services.AddScoped<ValidationFilterAtribute>();
builder.Services.Configure<ApiBehaviorOptions>(options => {
    options.SuppressModelStateInvalidFilter = true;
});

// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.ConfigureSqlContext(builder.Configuration);
builder.Services.ConfigureRepositoryManager();
builder.Services.ConfigureServicesManager();
builder.Services.ConfigureLoggerService();
builder.Services.AddAutoMapper(typeof (Program));



// builder.Services.AddTransient<IAuthService, AuthService>();
// builder.Services.AddScoped<IGenericRepository<Slider>, GenericRepository<Slider>>();
// builder.Services.AddScoped<IBaseService<Slider>, BaseService<Slider>>();
// builder.Services.AddScoped<IGenericRepository<Contact>, GenericRepository<Contact>>();
// builder.Services.AddScoped<IBaseService<Contact>, BaseService<Contact>>();
// builder.Services.AddScoped<IGenericRepository<Category>, GenericRepository<Category>>();
// builder.Services.AddScoped<IBaseService<Category>, BaseService<Category>>();
// builder.Services.AddScoped<IBaseService<About>, BaseService<About>>();
// builder.Services.AddScoped<IGenericRepository<About>, GenericRepository<About>>();
// builder.Services.AddScoped<IBaseService<Article>, BaseService<Article>>();
// builder.Services.AddScoped<IGenericRepository<Article>, GenericRepository<Article>>();
// builder.Services.AddScoped<IBaseService<Comment>, BaseService<Comment>>();
// builder.Services.AddScoped<IGenericRepository<Comment>, GenericRepository<Comment>>();

builder.Services.AddIdentity<User, Role>(options =>
{
    options.User.RequireUniqueEmail = true;
    options.User.AllowedUserNameCharacters = "leventKOMAN1234!_*";

    options.Password.RequiredLength = 8;
    options.Password.RequireDigit = true;
    options.Password.RequireLowercase = true;
    options.Password.RequireUppercase = true;
    options.Password.RequireNonAlphanumeric = true;

    options.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromDays(14);
    options.Lockout.MaxFailedAccessAttempts = 3;
}).AddEntityFrameworkStores<DataContext>()
    .AddPasswordValidator<PasswordValidator>()
    .AddErrorDescriber<ErrorDescriber>();

// builder.Services.AddDbContext<DataContext>(x =>
//     x.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection")
//     ));

var app = builder.Build();

var logger = app.Services.GetRequiredService<ILoggerService>();
app.ConfigureExceptionHandler(logger);

using (var scope = app.Services.CreateScope())
{
     var db = scope.ServiceProvider.GetRequiredService<DataContext>();
     db.Database.Migrate();
 }

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}
if (app.Environment.IsProduction()) {
    app.UseHsts();
}

app.UseHttpsRedirection();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();
app.Run();

