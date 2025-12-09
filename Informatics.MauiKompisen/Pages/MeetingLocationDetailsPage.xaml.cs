using Informatics.MauiKompisen.ViewModels;

namespace Informatics.MauiKompisen.Pages;

[QueryProperty(nameof(MeetingLocationId), "MeetingLocationId")]
public partial class MeetingLocationDetailsPage : ContentPage
{
    private readonly MeetingLocationDetailsViewModel _viewModel;
    private bool _isNavigatedTo = false;

    private int _meetingLocationId;
    public int MeetingLocationId
    {
        get => _meetingLocationId;
        set
        {
            _meetingLocationId = value;
            LoadMeetingLocationAsync (_meetingLocationId);
        }
    }

    public MeetingLocationDetailsPage(MeetingLocationDetailsViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = _viewModel = viewModel;
    }
    
    protected override async void OnNavigatedTo(NavigatedToEventArgs args)
    {
        base.OnNavigatedTo(args);
        if (_meetingLocationId > 0)
        {
            await LoadMeetingLocationAsync(_meetingLocationId);
        }
    }
    
    private async Task LoadMeetingLocationAsync(int meetingLocationId)
    {
        if (_viewModel != null)
        {
            await _viewModel.LoadMeetingLocationAsync(meetingLocationId);
        }
    }
}