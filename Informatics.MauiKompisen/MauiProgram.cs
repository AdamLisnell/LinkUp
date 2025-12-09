using System.Reflection;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Configuration;
using Informatics.MauiKompisen.Contexts;
using Microsoft.EntityFrameworkCore;
using Informatics.MauiKompisen.Interfaces;
using Informatics.MauiKompisen.Services;
using Informatics.MauiKompisen.Pages;
using Informatics.MauiKompisen.ViewModels;
using Informatics.MauiKompisen.Models;

namespace Informatics.MauiKompisen;

public static class MauiProgram
{
	public static MauiApp CreateMauiApp()
	{
		var builder = MauiApp.CreateBuilder();
		builder
			.UseMauiApp<App>()
			.ConfigureFonts(fonts =>
			{
				fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
				fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
			});

		var assembly = Assembly.GetExecutingAssembly();
		string appsettingsFileName = "Informatics.MauiKompisen.appsettings.json";
		using (var stream = assembly.GetManifestResourceStream(appsettingsFileName))
		{
			if (stream != null)
			{
				builder.Configuration.AddJsonStream(stream);
			}
		}

		// Add database context to the service collection
		builder.Services.AddDbContext<MauiKompisenContext>(options =>
		{
			var connectionString = builder.Configuration.GetConnectionString("Kompis_Appen");
			options.UseSqlServer(connectionString);
		});

    	builder.Services.AddScoped<IMeetingService, MeetingService>();
		builder.Services.AddScoped<IFriendService, FriendService>();
		builder.Services.AddScoped<IEventService, EventService>();
		builder.Services.AddScoped<IMeetingLocationService, MeetingLocationService>();
		builder.Services.AddScoped<IndexService>();
		
    
		// Use Singleton for ViewModels that manage lists
		builder.Services.AddSingleton<FriendsViewModel>();
		builder.Services.AddSingleton<MeetingsViewModel>();
		builder.Services.AddSingleton<EventsViewModel>();

		builder.Services.AddSingleton<IndexViewModel>();
    
		// Use Transient for ViewModels that manage single detail pages
		builder.Services.AddTransient<FriendDetailsViewModel>();
		builder.Services.AddTransient<MeetingDetailsViewModel>();
		builder.Services.AddTransient<EventDetailsViewModel>();
		builder.Services.AddTransient<MeetingLocationDetailsViewModel>();

		// Register Pages
		builder.Services.AddSingleton<FriendPage>();
		builder.Services.AddTransient<FriendDetailsPage>();
		builder.Services.AddSingleton<MeetingPage>();
		builder.Services.AddTransient<MeetingDetailsPage>();
		builder.Services.AddTransient<MeetingLocationDetailsPage>();
		builder.Services.AddSingleton<EventPage>();
		builder.Services.AddTransient<EventDetailsPage>();
		builder.Services.AddSingleton<Pages.Index>();


#if DEBUG
		builder.Logging.AddDebug();
#endif

		return builder.Build();
	}
}
