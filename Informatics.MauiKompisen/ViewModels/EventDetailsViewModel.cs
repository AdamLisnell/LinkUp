using Informatics.MauiKompisen.Interfaces;
using Informatics.MauiKompisen.Models;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System.Collections.ObjectModel;
using Microsoft.EntityFrameworkCore.Diagnostics;

namespace Informatics.MauiKompisen.ViewModels;

public partial class EventDetailsViewModel : BaseViewModel
{
    private readonly IEventService _eventService;
    private readonly IMeetingService _meetingService;

    public ObservableCollection<Meeting> Meetings { get; } = new();

    [ObservableProperty]
    private Event evt;

    public EventDetailsViewModel(IEventService eventService, IMeetingService meetingService)
    {
        _eventService = eventService;
        _meetingService = meetingService;

        SaveEventCommand = new AsyncRelayCommand(SaveEventAsync);
        DeleteEventCommand = new AsyncRelayCommand(DeleteEventAsync);
    }

    public IAsyncRelayCommand SaveEventCommand { get; }
    public IAsyncRelayCommand DeleteEventCommand { get; }

    public async Task LoadEventAsync(int eventId)
    {
        if (IsBusy) return; //Prevent multiple calls

        try
        {
            IsBusy = true;

            if (eventId == -1)
            {
                //If eventId is -1, create a new event
                Evt = new Event();
            }
            else
            {
                //Otherwise, load existing event
                Evt = await _eventService.GetEventByEventIdAsync(eventId) ?? new Event();
            }

            await LoadMeetingsAsync();
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error loading event: {ex.Message}");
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

    private async Task SaveEventAsync()
    {
        if (IsBusy) return;

        try
        {
            IsBusy = true;

            // Validate required fields
            if (string.IsNullOrWhiteSpace(Evt.EventName))
            {
                await Shell.Current.DisplayAlert("Validation Error", "Please fill out all fields.", "OK");
                return;
            }
            await _eventService.SaveEventAsync(Evt);
            await Shell.Current.GoToAsync("..");
        }
        catch (Exception ex)
        {
            string errorMessage = "Failed to save event.";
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

    private async Task DeleteEventAsync()
    {
        if (IsBusy) return;

        try
        {
            IsBusy = true;

            bool confirm = await Shell.Current.DisplayAlert(
                "Confirm Deletion",
                "Are you sure you want to delete this event?",
                "Yes", "No");

            if (confirm)
            {
                await _eventService.DeleteEventByEventIdAsync(Evt.EventId);
                await Shell.Current.GoToAsync("..");
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error deleting event: {ex.Message}");
            await Shell.Current.DisplayAlert("Error", "Failed to delete event.", "OK");
        }
        finally
        {
            IsBusy = false;
        }
    }
}