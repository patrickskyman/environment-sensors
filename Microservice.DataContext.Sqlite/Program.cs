using Microservice.EntityModels; // To use AddMicroservicedContext method.

#region Configure the web server host and services.
var builder = WebApplication.CreateBuilder(args);
builder.Services.AddRazorPages();
builder.Services.AddMicroserviceContext();
builder.Services.AddRequestDecompression();

var app = builder.Build();
#endregion

#region Configure the HTTP pipeline and routes
// Seed the database (place this BEFORE app.Run())
using (var scope = app.Services.CreateScope())  // Create a scope for context access
{
    var services = scope.ServiceProvider;
    var context = services.GetRequiredService<MicroserviceContext>();
    await context.SeedAsync(); 
}

if (!app.Environment.IsDevelopment())
{
  app.UseHsts();
}

app.UseDefaultFiles(); // index.html, default.html, and so on. 
app.UseStaticFiles();

app.MapRazorPages();
app.MapGet("/hello", () =>
    $"Environment is {app.Environment.EnvironmentName}");
#endregion

app.Run(); // Start the web server, host the website, and wait for requests. app.Run(); // This is a thread-blocking call.
WriteLine("This executes after the web server has stopped!");