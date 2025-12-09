using Informatics.MauiKompisen.Interfaces;
using Informatics.MauiKompisen.Models;
using Informatics.MauiKompisen.Pages;
using Informatics.MauiKompisen.Services;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Microsoft.Maui.Controls;
using System.Collections.ObjectModel;



namespace Informatics.MauiKompisen.ViewModels;

public partial class IndexViewModel : BaseViewModel
{
    public ObservableCollection<Meeting> UpcomingMeetings { get; } = new();
    private List<Meeting> _allMeetings = new List<Meeting>();
    private readonly IndexService _indexService;
    private readonly IMeetingService _meetingService;
    private readonly IFriendService _friendService;

    public IndexViewModel(IndexService indexService, IMeetingService meetingService, IFriendService friendService)
    {
        _indexService = indexService;
        _meetingService = meetingService;
        _friendService = friendService;
        Title = "Link uPP";

        RefreshCommand = new AsyncRelayCommand(RefreshDataAsync);
        OpenAddFriendCommand = new AsyncRelayCommand(NavigateToAddFriend);
        OpenAddMeetingCommand = new AsyncRelayCommand(NavigateToAddMeeting);
        OpenAddEventCommand = new AsyncRelayCommand(NavigateToAddEvent);
        //OpenMeetingDetailsCommand = new RelayCommand<int>(OpenMeetingDetails);
    }

    public IAsyncRelayCommand RefreshCommand { get; }
    public IAsyncRelayCommand OpenAddFriendCommand { get; }
    public IAsyncRelayCommand OpenAddMeetingCommand { get; }
    public IAsyncRelayCommand OpenAddEventCommand { get; }
    public IRelayCommand<int> OpenMeetingDetailsCommand { get; }
    private async Task RefreshDataAsync()
{
    if (IsBusy) return; // Prevent multiple calls

    try
    {
        IsBusy = true;
        
        // Get the next upcoming meetings
        var meetings = await _meetingService.GetMeetingsAsync();
        
        // Filter to future meetings and sort by date
        var upcomingMeetings = meetings
            .Where(m => m.MeetingDate > DateTime.Now.Date)  // Filter to future meetings
            .OrderBy(m => m.MeetingDate)  // Sort by date ascending (nearest first)
            .Take(8)                      // Take only the first 4
            .ToList();
        
        UpcomingMeetings.Clear();
        foreach (var meeting in upcomingMeetings)
        {
            UpcomingMeetings.Add(meeting);
        }
    }
    catch (Exception ex)
    {
        Console.WriteLine($"Error loading upcoming meetings: {ex.Message}");
    }
    finally
    {
        IsBusy = false;
    }
}

    private async Task NavigateToAddFriend()
    {
       // await Shell.Current.GoToAsync("//Friends");
        await Shell.Current.GoToAsync($"{nameof(FriendDetailsPage)}?FriendId=-1");
    }
    private async Task NavigateToAddMeeting()
    {
      //  await Shell.Current.GoToAsync("//Meetings");
        await Shell.Current.GoToAsync($"{nameof(MeetingDetailsPage)}?MeetingId=-1");
    }

    private async Task NavigateToAddEvent()
    {
        await Shell.Current.GoToAsync($"{nameof(EventDetailsPage)}?EventId=-1");
    }
}