using Informatics.MauiKompisen.Interfaces;
using Informatics.MauiKompisen.Models;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System.Collections.ObjectModel;

namespace Informatics.MauiKompisen.ViewModels;

public partial class MeetingLocationDetailsViewModel : BaseViewModel
{
    private readonly IMeetingLocationService _meetingLocationService;

    public ObservableCollection<Meeting> Meetings { get; } = new();

    [ObservableProperty]
    private MeetingLocation meetingLocation;

    public MeetingLocationDetailsViewModel(IMeetingLocationService meetingLocationService)
    {
        _meetingLocationService = meetingLocationService;

        // Initialize with an empty collection to prevent binding errors
        Meetings = new ObservableCollection<Meeting>();

        SaveMeetingLocationCommand = new AsyncRelayCommand(SaveMeetingLocationAsync);
    }

    public IAsyncRelayCommand SaveMeetingLocationCommand { get; }

    public async Task LoadMeetingLocationAsync(int meetingLocationId)
    {
        if (IsBusy) return; //Prevent multiple calls

        try
        {
            IsBusy = true;

            if (meetingLocationId == -1)
            {
                //If meetingLocationId is -1, create a new meeting location
                MeetingLocation = new MeetingLocation
                {
                    MeetingLocationName = string.Empty,
                    MeetingLocationAddress = string.Empty,
                    MeetingLocationCity = string.Empty
                };
            }
            else
            {
                //Otherwise, load existing meeting location
                MeetingLocation = await _meetingLocationService.GetMeetingLocationByMeetingLocationIdAsync(meetingLocationId) ?? new MeetingLocation
                {
                    MeetingLocationName = string.Empty,
                    MeetingLocationAddress = string.Empty,
                    MeetingLocationCity = string.Empty
                };
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error loading meeting location: {ex.Message}");
        }
        finally
        {
            IsBusy = false;
        }
    }

    private async Task SaveMeetingLocationAsync()
    {
        if (IsBusy) return;

        try
        {
            IsBusy = true;

            // Validate required fields
            if (string.IsNullOrWhiteSpace(MeetingLocation.MeetingLocationName) || string.IsNullOrWhiteSpace(MeetingLocation.MeetingLocationAddress) || string.IsNullOrWhiteSpace(MeetingLocation.MeetingLocationCity))
            {
                await Shell.Current.DisplayAlert("Validation Error", "Please fill out all fields.", "OK");
                return;
            }
            await _meetingLocationService.SaveMeetingLocationAsync(MeetingLocation);
            await Shell.Current.GoToAsync("..");
        }
        catch (Exception ex)
        {
            string errorMessage = "Failed to save meeting location.";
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

}