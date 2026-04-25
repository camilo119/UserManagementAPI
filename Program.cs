var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();


var app = builder.Build();

//1.Error-Handling middleware First
app.Use(async(context, next) =>
{
    try
    {
        await next();
    }
    catch(Exception ex)
    {
        Console.WriteLine($"Unhandled exception: {ex.Message}");

        context.Response.StatusCode = 500;
        context.Response.ContentType ="application/json";

        await context.Response.WriteAsync("{\"error\":\"Internal server error.\"}");
    }
});
//authentication middleware
app.Use(async (context, next) =>
{
    var token = context.Request.Headers["Authorization"].ToString().Trim();

    if(token != "Bearer valid-token")
    {
        context.Response.StatusCode = 401;
        context.Response.ContentType = "application/json";

        await context.Response.WriteAsync("{\"error\":\"Unauthorized\"}");
       
        return;
    }
    await next();
});

if(app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

//app.UseHttpsRedirection();

app.UseAuthorization();

//add Logging Middleware
app.Use(async (context, next) =>
{
    Console.WriteLine($"Request: {context.Request.Method} {context.Request.Path}");
    await next();
    Console.WriteLine($"Response: {context.Response.StatusCode}");
});

app.MapControllers();

app.Run();