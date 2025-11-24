using Microsoft.EntityFrameworkCore;
using Cybercorp.Data;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<CybercorpContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddControllers();

var app = builder.Build();

using(var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider.GetRequiredService<CybercorpContext>();
    context.Database.EnsureCreated();
}

app.MapControllers();
app.Run();
