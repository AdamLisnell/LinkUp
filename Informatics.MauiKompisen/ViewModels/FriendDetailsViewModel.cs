using Informatics.MauiKompisen.Interfaces;
using Informatics.MauiKompisen.Models;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System.Collections.ObjectModel;
using Microsoft.EntityFrameworkCore.Diagnostics;

namespace Informatics.MauiKompisen.ViewModels;

public partial class FriendDetailsViewModel : BaseViewModel
{
    private readonly IFriendService _friendService;
    private readonly IMeetingService _meetingService;

    public ObservableCollection<Meeting> Meetings { get; } = new();

    [ObservableProperty]
    private Friend friend;

    public FriendDetailsViewModel(IFriendService friendService, IMeetingService meetingService)
    {
        _friendService = friendService;
        _meetingService = meetingService;

        SaveFriendCommand = new AsyncRelayCommand(SaveFriendAsync);
        DeleteFriendCommand = new AsyncRelayCommand(DeleteFriendAsync);
    }

    public IAsyncRelayCommand SaveFriendCommand { get; }
    public IAsyncRelayCommand DeleteFriendCommand { get; }

    public async Task LoadFriendAsync(int friendId)
    {
        if (IsBusy) return; //Prevent multiple calls

        try
        {
            IsBusy = true;

            if (friendId == -1)
            {
                //If friendId is -1, create a new friend
                Friend = new Friend();
            }
            else
            {
                //Oterwise, load existing employee
                Friend = await _friendService.GetFriendByFriendIdAsync(friendId) ?? new Friend();
            }

            await LoadMeetingsAsync();
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error loading friend: {ex.Message}");
        }
        finally
        {
            IsBusy = false;
        }
    }

    private async Task LoadMeetingsAsync()
    {
        try
        {
            var meetings = await _meetingService.GetMeetingsAsync();
            Meetings.Clear();
            foreach (var meeting in meetings)
                Meetings.Add(meeting);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error loading meetings: {ex.Message}");
        }
    }

    private async Task SaveFriendAsync()
    {
        if (IsBusy) return;

        try
        {
            IsBusy = true;

            // Validate required fields
            if (string.IsNullOrWhiteSpace(Friend.FriendName) || string.IsNullOrWhiteSpace(Friend.FriendCity) || string.IsNullOrWhiteSpace(Friend.FriendCity))
            {
                await Shell.Current.DisplayAlert("Validation Error", "Please fill out all fields.", "OK");
                return;
            }
            await _friendService.SaveFriendAsync(Friend);
            await Shell.Current.GoToAsync("..");
        }
        catch (Exception ex)
        {
            string errorMessage = "Failed to save friend.";
            if (ex is InvalidOperationException && ex.InnerException != null)
            {
                errorMessage += $": {ex.Message}\nDetails: {ex.InnerException.Message}";
            }
            else
            {
                errorMessage += $": {ex.Message}";
            }
            await Shell.Current.DisplayAlert("Error", errorMessage, "OK");
        }
        finally
        {
            IsBusy = false;
        }
    }

    private async Task DeleteFriendAsync()
    {
        if (IsBusy) return;

        try
        {
            IsBusy = true;

            bool confirm = await Shell.Current.DisplayAlert(
                "Confirm Deletion",
                "Are you sure you want to delete this friend?",
                "Yes", "No");

            if (confirm)
            {
                await _friendService.DeleteFriendByFriendIdAsync(Friend.FriendId);
                await Shell.Current.GoToAsync("..");
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error deleting friend: {ex.Message}");
            await Shell.Current.DisplayAlert("Error", "Failed to delete friend.", "OK");
        }
        finally
        {
            IsBusy = false;
        }
    }
}