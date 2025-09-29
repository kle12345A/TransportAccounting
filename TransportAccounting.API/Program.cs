using Microsoft.EntityFrameworkCore;
using System.Net;
using TransportAccounting.Application.Mapping;
using TransportAccounting.Infrastructure.Context;
using TransportAccounting.Infrastructure.Extentions;

namespace TransportAccounting.API;

public class Program
{
    public static void Main(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);

        // Add services to the container.
        // Đăng ký DbContext
        builder.Services.AddDbContext<TransportDbContext>(options =>
             options.UseSqlServer(builder.Configuration.GetConnectionString("TransportDb")));
        builder.Services.AddControllers();
        // Register all repositories & services
        builder.Services.AddApplicationServices();
        // Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
        builder.Services.AddEndpointsApiExplorer();
        builder.Services.AddSwaggerGen();
        //Đăng ký Mapper

        builder.Services.AddAutoMapper(typeof(MappingProfile));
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
    }
}
