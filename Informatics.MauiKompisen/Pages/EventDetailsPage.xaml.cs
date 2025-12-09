using Informatics.MauiKompisen.ViewModels;

namespace Informatics.MauiKompisen.Pages;

[QueryProperty(nameof(EventId), "EventId")]
public partial class EventDetailsPage : ContentPage
{
    private readonly EventDetailsViewModel _viewModel;

    private int _eventId;
    public int EventId
    {
        get => _eventId;
        set
        {
            _eventId = value;
            LoadEventAsync(_eventId);
        }
    }

    public EventDetailsPage(EventDetailsViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = _viewModel = viewModel;
    }
    
    protected override async void OnNavigatedTo(NavigatedToEventArgs args)
    {
        base.OnNavigatedTo(args);

        if (_eventId > 0)
        {
            await LoadEventAsync(_eventId);
        }
    }
    
    private async Task LoadEventAsync(int eventId)
    {
        if (_viewModel != null)
        {
            await _viewModel.LoadEventAsync(eventId);
        }
    }
}