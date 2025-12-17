using Microsoft.EntityFrameworkCore;
using WebApiExamplePoject2.DAL.EFCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<WebApiExampleProject2DbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

app.UseSwagger();
app.UseSwaggerUI();

app.UseHttpsRedirection();


app.MapGet("/", context =>
{
    context.Response.Redirect("/swagger/index.html");
    return Task.CompletedTask;
});

app.UseAuthorization();

app.MapControllers();

app.Run();
