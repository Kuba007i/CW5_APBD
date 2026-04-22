using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;

namespace cw5;

class Program
{
    static void Main(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);

        builder.Services.AddControllers();

        var app = builder.Build();

        app.MapControllers();

        app.Run();
    }
}