using Informatics.MauiKompisen.ViewModels;

namespace Informatics.MauiKompisen.Pages;

[QueryProperty(nameof(MeetingId), "MeetingId")]
public partial class MeetingDetailsPage : ContentPage
{
    private readonly MeetingDetailsViewModel _viewModel;
    
    private int _meetingId;
    public int MeetingId
    {
        get => _meetingId;
        set
        {
            _meetingId = value;
            LoadMeetingAsync(_meetingId);
        }
    }
    
    public MeetingDetailsPage(MeetingDetailsViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = _viewModel = viewModel;
    }
    
    protected override async void OnNavigatedTo(NavigatedToEventArgs args)
    {
        base.OnNavigatedTo(args);
        if (_meetingId > 0)
        {
            await LoadMeetingAsync(_meetingId);
        }
    }
    
    private async Task LoadMeetingAsync(int meetingId)
    {
        if (_viewModel != null)
        {
            await _viewModel.LoadMeetingAsync(meetingId);
        }
    }
}