using Informatics.MauiKompisen.ViewModels;

namespace Informatics.MauiKompisen.Pages;
public partial class EventPage : ContentPage
{
	public EventPage(EventsViewModel viewModel)
	{
		InitializeComponent();
		BindingContext = viewModel;
	}
	protected override void OnAppearing()
	{
		base.OnAppearing();
		var viewModel = BindingContext as EventsViewModel;
		viewModel?.RefreshCommand.Execute(null);
	}
}