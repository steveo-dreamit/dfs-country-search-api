
using dfs_country_search.Application.Interfaces;
using dfs_country_search.Application.Managers;
using dfs_country_search.Application.Services;

namespace dfs_country_search
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.
            builder.Services.AddScoped<
                ICountrySearchService,
                CountrySearchService>();

            builder.Services.AddScoped<
                ICountrySearchManager,
                CountrySearchManager>();

            builder.Services.AddControllers();            
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen();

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
}
