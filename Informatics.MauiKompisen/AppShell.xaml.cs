using Informatics.MauiKompisen.Pages;

namespace Informatics.MauiKompisen;

public partial class AppShell : Shell
{
	public AppShell()
	{
		InitializeComponent();

		Routing.RegisterRoute(nameof(MeetingDetailsPage), typeof(MeetingDetailsPage));
		Routing.RegisterRoute(nameof(FriendDetailsPage), typeof(FriendDetailsPage));
		Routing.RegisterRoute(nameof(EventDetailsPage), typeof(EventDetailsPage));
		Routing.RegisterRoute(nameof(MeetingLocationDetailsPage), typeof(MeetingLocationDetailsPage));
	}
}
