
using BirthdayNotifications.Data;
using BirthdayNotifications.Data.Repositories;
using BirthdayNotifications.Interfaces;
using BirthdayNotifications.Managers;
using BirthdayNotifications.Services;
using BirthdayNotifications.Services.Telegram;
using BirthdayNotifications.Validators;
using FluentValidation;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Quartz;

var host = Host.CreateDefaultBuilder(args)
    .ConfigureAppConfiguration((context, config) =>
    {
        config.AddUserSecrets<Program>(optional: true);
    })
    .ConfigureServices((context, services) =>
    {
        services.AddDbContext<AppDbContext>(opt => opt.UseNpgsql(context.Configuration.GetConnectionString("Default")));

        // Repositories
        services.AddScoped<IPersonRepository, PersonRepository>();
        services.AddScoped<IReminderRuleRepository, ReminderRuleRepository>();

        // Telegram Services
        services.AddScoped<FsmHandler>();
        services.AddScoped<CallbackHandler>();
        services.AddScoped<UpdateRouter>();
        services.AddScoped<MessageRenderer>();
        services.AddSingleton<UserStateManager>();
        services.AddSingleton<IBotService, BotService>();
        services.AddSingleton<IReminderScheduler, ReminderScheduler>();

        // Validation
        services.AddValidatorsFromAssemblyContaining<PersonNameValidator>();
        services.AddScoped<IValidator<string>, PersonNameValidator>();

        // Quartz
        services.AddQuartz(x => { });
        services.AddQuartzHostedService(x => x.WaitForJobsToComplete = true);

        // Hosted Services
        services.AddHostedService<SchedulerBootstrapHostedService>();
        services.AddHostedService<BotHostedService>();
    })
    .Build();

using (var scope = host.Services.CreateScope())
{
    var dbContext = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    try
    {
        await dbContext.Database.MigrateAsync();
        Console.WriteLine("Database migrations have been successfully applied.");
    }
    catch (Exception ex)
    {
        Console.WriteLine($"Error while applying migrations: {ex.Message}");
        throw;
    }
}

await host.RunAsync();
