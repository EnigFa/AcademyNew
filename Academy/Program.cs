using Academy.Context;
using Academy.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Configuration;

namespace Academy;

internal class Program
{
    static async Task Main(string[] args)
    {
        var services = new ServiceCollection();

        services.AddDbContext<AcademyDbContext>(options =>
        {
            DbContextConfigurator.Configure(options);
        });

       
        services.AddScoped<SubjectService>();
        services.AddScoped<GroupService>();
        services.AddScoped<Academy>();

        var provider = services.BuildServiceProvider();

        using var scope = provider.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<AcademyDbContext>();

      
        if (await context.Database.CanConnectAsync())
        {
            Console.WriteLine(" Підключення до БД встановлено");

       
            var subjectService = scope.ServiceProvider.GetRequiredService<SubjectService>();

            try
            {
              
                var math = await subjectService.AddSubject("Математика", "Вища математика");
                Console.WriteLine($" Додано: {math.Name} (ID: {math.Id})");

                
                var subjects = await subjectService.GetAllSubjects();
                Console.WriteLine($" Предметів: {subjects.Count}");

                var found = await subjectService.GetSubjectById(math.Id);
                Console.WriteLine($" Знайдено: {found?.Name}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($" Помилка: {ex.Message}");
            }
        }
        else
        {
            Console.WriteLine("❌ Не вдалось підключитись до БД");
        }
    }
}
