using Serilog;
using LolVPN.Bot.Extensions;
using LolVPN.Bot.Interfaces;
using LolVPN.Bot.Providers;
using LolVPN.Bot.Services;
using LolVPN.Bot.Settings;

internal class Program
{
    private static void Main(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);

        ConfigureLogging(builder);
        ConfigureCervices(builder);

        var app = builder.Build();

        app.Run();
    }

    private static void ConfigureLogging(WebApplicationBuilder builder)
    {
        Log.Logger = new LoggerConfiguration()
            .ReadFrom.Configuration(builder.Configuration)
            .Enrich.FromLogContext()
            .CreateLogger();

        builder.Host.UseSerilog(Log.Logger);
    }

    private static void ConfigureCervices(WebApplicationBuilder builder)
    {
    
        builder.Services.Configure<BotSettings>(builder.Configuration.GetSection(nameof(BotSettings)));
        builder.Services.Configure<AdminSettings>(builder.Configuration.GetSection(nameof(AdminSettings)));

        builder.Services
            .AddSingleton<IMessagesProvider, MessagesProvider>()
            .AddSingleton<IKeyboardsProvider, KeyboardsProvider>()
            .AddSingleton<IMessageParametersProvider, MessageParametersProvider>()
            .AddSingleton<ICallbackDataProvider, CallbackDataProvider>();

        builder.Services.AddCommandHandlers();

        builder.Services.AddSingleton<KeyApiService>(sp =>
        {
            var client = new HttpClient { BaseAddress = new Uri("http://localhost:5281") };
            return new KeyApiService(client);
        });

        builder.Services.AddSingleton<SubApiService>(sp =>
        {
            var client = new HttpClient { BaseAddress = new Uri("http://localhost:5281") };
            return new SubApiService(client);
        });

        builder.Services.AddSingleton<IBotService, BotService>();

        builder.Services.AddSingleton<ProfileApiService>(sp =>
        {
            var client = new HttpClient { BaseAddress = new Uri("http://localhost:5281") };
            return new ProfileApiService(client);
        });

        builder.Services.AddSingleton<UserApiService>(sp =>
        {
            var client = new HttpClient { BaseAddress = new Uri("http://localhost:5281") };
            return new UserApiService(client);
        });
        builder.Services.AddSingleton<StatsApiService>(sp =>{
            var client = new HttpClient { BaseAddress = new Uri("http://localhost:5281") };
            return new StatsApiService(client);
        });

        builder.Services.AddHostedService<UpdateHandlerService>();
    }
}