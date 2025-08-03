using Helper.Dapper;
using Newtonsoft.Json.Serialization;
using Service.Interface;
using Service.Services;

var builder = WebApplication.CreateBuilder(args);

Helper.Dapper.DbConn.ConnectionString = builder.Configuration.GetConnectionString("DefaultConnection");

// Add services to the container.

builder.Services.AddControllers()
.AddJsonOptions(options =>
 {
     options.JsonSerializerOptions.PropertyNamingPolicy = null;
 });
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddScoped<IBlogCategoryInterface, BlogCategoryService>();
builder.Services.AddScoped<IBlogTagsInterface, BlogTagsService>();
builder.Services.AddScoped<IBlogPostsInterface, BlogPostsService>();
builder.Services.AddScoped<IBlogPostTagsInterface, BlogPostTagsService>();
builder.Services.AddScoped<ILoginInterface, LoginService>();
builder.Services.AddScoped<IUserInterface, RegistrationService>();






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
