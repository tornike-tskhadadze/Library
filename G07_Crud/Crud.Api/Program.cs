using Crud.Domain.Interfaces;
using Crud.Repository;
using Crud.Repository.Database;
using Microsoft.EntityFrameworkCore;

namespace Crud.Api
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            builder.Services.AddControllers();
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen();
            builder.Services.AddScoped<IPersonRepository, PersonRepository>();
            //builder.Services.AddTransient<IMyInterface, MyClass>();
            //builder.Services.AddSingleton<IMyInterface, MyClass>();
            builder.Services.AddScoped<IMyInterface, MyClass>();

            builder.Services.AddDbContext<PersonDbContext>(options => 
                options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

            var app = builder.Build();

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
}
