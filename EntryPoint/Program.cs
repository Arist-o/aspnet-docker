var builder = WebApplication.CreateBuilder(args);

var app = builder.Build();

app.MapGet("/", async () =>
{
    return new
    {
        message = "aspnet in Docker",
        version = "v1"
    };
});

app.MapGet("/health", async () =>
    {
        return new
        {
            status = "ok",
            version = "v2"
        };
    }
);

app.MapGet("/info", async () =>
{
    return new
    {
        environment = $"{builder.Configuration.GetValue<string>("APP_ENV")}",
        student_group = $"{builder.Configuration.GetValue<string>("STUDENT_GROUP")}"
    };
});

app.Run();

public partial class Program { }
