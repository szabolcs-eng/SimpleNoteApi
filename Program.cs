using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using SimpleNoteApi.Controllers;

namespace SimpleNoteApi
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // --- SZOLGÁLTATÁSOK HOZZÁADÁSA ---

            builder.Services.AddControllers();

            // ITT VOLT A HIBA: Ha ez a sor piros, akkor a csomag nincs jól telepítve (lásd lentebb)
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen();

            var app = builder.Build();

            // --- HTTP KÉRÉSEK KEZELÉSE ---

            // Ha fejlesztõi módban vagyunk, bekapcsoljuk a Swaggert
            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI(); // Ez adja a kék felületet
            }

            app.UseHttpsRedirection();

            app.UseAuthorization();

            app.MapControllers();

            app.Run();
        }
    }
}