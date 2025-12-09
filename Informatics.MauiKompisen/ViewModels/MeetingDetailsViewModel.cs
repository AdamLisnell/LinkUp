using Informatics.MauiKompisen.Interfaces;
using Informatics.MauiKompisen.Models;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System.Collections.ObjectModel;
using Informatics.MauiKompisen.Pages;

namespace Informatics.MauiKompisen.ViewModels;

public partial class MeetingDetailsViewModel : BaseViewModel
{
    private readonly IMeetingService _meetingService;
    private readonly IMeetingLocationService _locationService;
    private readonly IFriendService _friendService;
    private readonly IEventService _eventService;

    [ObservableProperty]
    private Meeting meeting;

    [ObservableProperty]
    private TimeSpan meetingTime;

    [ObservableProperty]
    private MeetingLocation selectedLocation;

    [ObservableProperty]
    private Friend selectedFriend;

    [ObservableProperty]
    private Event selectedEvent;

    public ObservableCollection<MeetingLocation> Locations { get; } = new();

    public ObservableCollection<Event> AvailableEvents { get; } = new();

    public MeetingDetailsViewModel(
        IMeetingService meetingService,
        IMeetingLocationService locationService,
        IFriendService friendService,
        IEventService eventService)
    {
        _meetingService = meetingService;
        _locationService = locationService;
        _friendService = friendService;
        _eventService = eventService;

        SaveMeetingCommand = new AsyncRelayCommand(SaveMeetingAsync);
        DeleteMeetingCommand = new AsyncRelayCommand(DeleteMeetingAsync);
        OpenAddMeetingLocationCommand = new AsyncRelayCommand(OpenAddMeetingLocation);
        AddFriendToMeetingCommand = new AsyncRelayCommand(AddFriendToMeetingAsync);
        RemoveFriendCommand = new RelayCommand<MeetingFriend>(RemoveFriendFromMeeting);
        AddEventToMeetingCommand = new AsyncRelayCommand(AddEventToMeetingAsync);
        RemoveEventCommand = new RelayCommand<MeetingEvent>(RemoveEventFromMeeting);

        // Initialize default meeting if needed
        Meeting = new Meeting { MeetingDate = DateTime.Now };
        MeetingTime = DateTime.Now.TimeOfDay;
    }

    public IAsyncRelayCommand SaveMeetingCommand { get; }
    public IAsyncRelayCommand DeleteMeetingCommand { get; }
    public IAsyncRelayCommand OpenAddMeetingLocationCommand { get; }
    public IAsyncRelayCommand AddFriendToMeetingCommand { get; }
    public IRelayCommand<MeetingFriend> RemoveFriendCommand { get; }
    public IAsyncRelayCommand AddEventToMeetingCommand { get; }
    public IRelayCommand<MeetingEvent> RemoveEventCommand { get; }

    public ObservableCollection<Friend> AvailableFriends { get; } = new();

    public async Task LoadMeetingAsync(int meetingId)
    {
        if (IsBusy) return;

        try
        {
            IsBusy = true;

            // Load available locations
            var locations = await _locationService.GetMeetingLocationsAsync();
            Locations.Clear();
            foreach (var location in locations.OrderBy(l => l.MeetingLocationName))
            {
                Locations.Add(location);
            }

            // Load available friends
            await LoadAvailableFriendsAsync();

            // Load available events
            await LoadAvailableEventsAsync();

            if (meetingId == -1)
            {
                // Create a new meeting
                Meeting = new Meeting { MeetingDate = DateTime.Now };
                MeetingTime = DateTime.Now.TimeOfDay;
            }
            else
            {
                // Load existing meeting
                Meeting = await _meetingService.GetMeetingByMeetingIdAsync(meetingId) ?? new Meeting();

                // Set time portion
                MeetingTime = Meeting.MeetingDate.TimeOfDay;

                // Set selected location
                if (Meeting.MeetingLocationId > 0)
                {
                    SelectedLocation = Locations.FirstOrDefault(l => l.MeetingLocationId == Meeting.MeetingLocationId);
                }
            }
        }
        catch (Exception ex)
        {
            await Shell.Current.DisplayAlert("Error", "Failed to load meeting details.", "OK");
        }
        finally
        {
            IsBusy = false;
        }
    }

    // New method to load available friends
    private async Task LoadAvailableFriendsAsync()
    {
        try
        {
            var friends = await _friendService.GetFriendsAsync();
            AvailableFriends.Clear();

            foreach (var friend in friends.OrderBy(l => l.FriendName))
            {
                AvailableFriends.Add(friend);
            }
        }
        catch (Exception ex)
        {
            await Shell.Current.DisplayAlert("Error", "Failed to load friends.", "OK");
        }
    }

    // New method to add a friend to the meeting
    private async Task AddFriendToMeetingAsync()
    {
        if (IsBusy) return;

        if (Meeting.MeetingId == 0)
        {
            await Shell.Current.DisplayAlert("Error", "Please save the meeting before adding friends.", "OK");
            return;
        }

        if (SelectedFriend == null)
        {
            await Shell.Current.DisplayAlert("Error", "Please select a friend to add.", "OK");
            return;
        }

        try
        {
            IsBusy = true;

            // Check if the friend is already in the meeting
            bool friendAlreadyAdded = Meeting.MeetingFriends.Any(mf => mf.FriendId == SelectedFriend.FriendId);

            if (friendAlreadyAdded)
            {
                await Shell.Current.DisplayAlert("Information", $"{SelectedFriend.FriendName} is already attending this meeting.", "OK");
                return;
            }

            // Check if the friend already has a meeting on the same date
            var conflictingMeetings = await _friendService.GetFriendMeetingsOnDateAsync(
                SelectedFriend.FriendId,
                Meeting.MeetingDate.Date);

            if (conflictingMeetings.Any())
            {
                // Get details of the first conflicting meeting
                var conflict = conflictingMeetings.First();

                // Ask for confirmation
                bool confirmAdd = await Shell.Current.DisplayAlert(
                    "Scheduling Conflict",
                    $"{SelectedFriend.FriendName} already has a meeting on this date:\n" +
                    $"Meeting: {conflict.MeetingName}\n" +
                    $"Date: {conflict.MeetingDate:MMM dd, yyyy - HH:mm}\n" +
                    $"Location: {conflict.MeetingLocation?.MeetingLocationName ?? "Unknown"}\n\n" +
                    $"Are you sure you want to book this meeting?",
                    "Yes", "No");

                if (!confirmAdd)
                {
                    // User decided not to add the friend
                    return;
                }
            }

            // Create a new MeetingFriend relationship
            var meetingFriend = new MeetingFriend
            {
                MeetingId = Meeting.MeetingId,
                FriendId = SelectedFriend.FriendId,
                IsActive = true,
                Friend = SelectedFriend // Important: include the Friend reference for UI display
            };

            // Add to the meeting's collection
            Meeting.MeetingFriends.Add(meetingFriend);

            // Save changes to the database
            await _meetingService.AddFriendToMeetingAsync(Meeting.MeetingId, SelectedFriend.FriendId);

            // Refresh the meeting from the database to update the UI
            Meeting = await _meetingService.GetMeetingByMeetingIdAsync(Meeting.MeetingId) ?? Meeting;

            await Shell.Current.DisplayAlert("Success", $"{SelectedFriend.FriendName} added to the meeting.", "OK");
        }
        catch (Exception ex)
        {
            string errorMessage = $"Failed to add friend: {ex.Message}";
            if (ex.InnerException != null)
            {
                errorMessage += $"\nDetails: {ex.InnerException.Message}";
            }

            await Shell.Current.DisplayAlert("Error", errorMessage, "OK");
        }
        finally
        {
            IsBusy = false;
        }
    }

    // Add this method to handle friend removal
    private async void RemoveFriendFromMeeting(MeetingFriend meetingFriend)
    {
        if (meetingFriend == null || IsBusy) return;

        try
        {
            // Get friend name for the confirmation message
            string friendName = meetingFriend.Friend?.FriendName ?? "this friend";

            // Ask for confirmation
            bool confirm = await Shell.Current.DisplayAlert(
                "Confirm Removal",
                $"Are you sure you want to remove {friendName} from {Meeting.MeetingName}?",
                "Yes", "No");

            if (!confirm) return;

            IsBusy = true;

            // Call service method to remove the friend
            bool success = await _meetingService.RemoveFriendFromMeetingAsync(Meeting.MeetingId, meetingFriend.FriendId);

            if (success)
            {
                // Remove from local collection
                Meeting.MeetingFriends.Remove(meetingFriend);

                // Refresh the meeting from the database to ensure UI is in sync
                Meeting = await _meetingService.GetMeetingByMeetingIdAsync(Meeting.MeetingId) ?? Meeting;

                await Shell.Current.DisplayAlert("Success", $"{friendName} removed from the meeting.", "OK");
            }
            else
            {
                await Shell.Current.DisplayAlert("Error", $"Failed to remove {friendName} from the meeting.", "OK");
            }
        }
        catch (Exception ex)
        {
            string errorMessage = $"Error removing friend: {ex.Message}";
            if (ex.InnerException != null)
            {
                errorMessage += $"\nDetails: {ex.InnerException.Message}";
            }

            await Shell.Current.DisplayAlert("Error", errorMessage, "OK");
        }
        finally
        {
            IsBusy = false;
        }
    }


    // Add method to load available events
    private async Task LoadAvailableEventsAsync()
    {
        try
        {
            var events = await _eventService.GetEventsAsync();
            AvailableEvents.Clear();

            foreach (var evt in events.OrderBy(l => l.EventName))
            {
                AvailableEvents.Add(evt);
            }
        }
        catch (Exception ex)
        {
            await Shell.Current.DisplayAlert("Error", "Failed to load events.", "OK");
        }
    }

    // Add method to add an event to the meeting
    private async Task AddEventToMeetingAsync()
    {
        if (IsBusy) return;

        if (Meeting.MeetingId == 0)
        {
            await Shell.Current.DisplayAlert("Error", "Please save the meeting before adding events.", "OK");
            return;
        }

        if (SelectedEvent == null)
        {
            await Shell.Current.DisplayAlert("Error", "Please select an event to add.", "OK");
            return;
        }

        try
        {
            IsBusy = true;

            // Check if the event is already associated with the meeting
            bool eventAlreadyAdded = Meeting.MeetingEvents.Any(me => me.EventId == SelectedEvent.EventId);

            if (eventAlreadyAdded)
            {
                await Shell.Current.DisplayAlert("Information", $"'{SelectedEvent.EventName}' is already associated with this meeting.", "OK");
                return;
            }

            // Create a new MeetingEvent relationship
            var meetingEvent = new MeetingEvent
            {
                MeetingId = Meeting.MeetingId,
                EventId = SelectedEvent.EventId,
                IsActive = true,
                Event = SelectedEvent // Include the Event reference for UI display
            };

            // Add to the meeting's collection
            Meeting.MeetingEvents.Add(meetingEvent);

            // Save changes to the database
            await _meetingService.AddEventToMeetingAsync(Meeting.MeetingId, SelectedEvent.EventId);

            // Refresh the meeting from the database to update the UI
            Meeting = await _meetingService.GetMeetingByMeetingIdAsync(Meeting.MeetingId) ?? Meeting;

            await Shell.Current.DisplayAlert("Success", $"'{SelectedEvent.EventName}' added to the meeting.", "OK");
        }
        catch (Exception ex)
        {
            string errorMessage = $"Failed to add event: {ex.Message}";
            if (ex.InnerException != null)
            {
                errorMessage += $"\nDetails: {ex.InnerException.Message}";
            }

            await Shell.Current.DisplayAlert("Error", errorMessage, "OK");
        }
        finally
        {
            IsBusy = false;
        }
    }

    // Add this method to handle event removal
    private async void RemoveEventFromMeeting(MeetingEvent meetingEvent)
    {
        if (meetingEvent == null || IsBusy) return;

        try
        {
            // Get event name for the confirmation message
            string eventName = meetingEvent.Event?.EventName ?? "this event";

            // Ask for confirmation
            bool confirm = await Shell.Current.DisplayAlert(
                "Confirm Removal",
                $"Are you sure you want to remove '{eventName}' from {Meeting.MeetingName}?",
                "Yes", "No");

            if (!confirm) return;

            IsBusy = true;

            // Call service method to remove the event
            bool success = await _meetingService.RemoveEventFromMeetingAsync(Meeting.MeetingId, meetingEvent.EventId);

            if (success)
            {
                // Remove from local collection
                Meeting.MeetingEvents.Remove(meetingEvent);

                // Refresh the meeting from the database to ensure UI is in sync
                Meeting = await _meetingService.GetMeetingByMeetingIdAsync(Meeting.MeetingId) ?? Meeting;

                await Shell.Current.DisplayAlert("Success", $"'{eventName}' removed from the meeting.", "OK");
            }
            else
            {
                await Shell.Current.DisplayAlert("Error", $"Failed to remove '{eventName}' from the meeting.", "OK");
            }
        }
        catch (Exception ex)
        {
            string errorMessage = $"Error removing event: {ex.Message}";
            if (ex.InnerException != null)
            {
                errorMessage += $"\nDetails: {ex.InnerException.Message}";
            }

            await Shell.Current.DisplayAlert("Error", errorMessage, "OK");
        }
        finally
        {
            IsBusy = false;
        }
    }

    private async Task SaveMeetingAsync()
    {
        if (IsBusy) return;

        try
        {
            IsBusy = true;

            // Validate required fields
            if (string.IsNullOrWhiteSpace(Meeting.MeetingName))
            {
                await Shell.Current.DisplayAlert("Validation Error", "Meeting name is required.", "OK");
                return;
            }

            // Check if location is selected
            if (SelectedLocation == null)
            {
                await Shell.Current.DisplayAlert("Validation Error", "Please select a location.", "OK");
                return;
            }

            // Set the meeting date combining the date and time values
            DateTime combinedDateTime = Meeting.MeetingDate.Date.Add(MeetingTime);

            // Validate that the meeting date is in the future
            if (combinedDateTime <= DateTime.Now)
            {
                await Shell.Current.DisplayAlert("Validation Error", "You cannot set the date to a past date.", "OK");
                return;
            }

            // Set required properties with validated date
            Meeting.MeetingLocationId = SelectedLocation.MeetingLocationId;
            Meeting.MeetingDate = combinedDateTime;

            // Save meeting using the new instance
            await _meetingService.SaveMeetingAsync(Meeting);
            ResetForm();
            await Shell.Current.GoToAsync("..");
        }
        catch (Exception ex)
        {
            string errorMessage = "Failed to save meeting";

            // Try to extract more detailed error information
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

    private async Task DeleteMeetingAsync()
    {
        if (IsBusy) return;

        try
        {
            IsBusy = true;

            bool confirm = await Shell.Current.DisplayAlert(
                "Confirm Deletion",
                "Are you sure you want to delete this meeting?",
                "Yes", "No");

            if (confirm)
            {
                await _meetingService.DeleteMeetingByMeetingIdAsync(Meeting.MeetingId);
                await Shell.Current.GoToAsync("..");
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error deleting meeting: {ex.Message}");
            await Shell.Current.DisplayAlert("Error", "Failed to delete meeting.", "OK");
        }
        finally
        {
            IsBusy = false;
        }
    }

    // Add this method to handle opening the location page
    private async Task OpenAddMeetingLocation() => OpenMeetingLocationDetails(-1);

    private async void OpenMeetingLocationDetails(int meetingLocationId)
    {
        await Shell.Current.GoToAsync($"{nameof(MeetingLocationDetailsPage)}?MeetingLocationId={meetingLocationId}");
    }

    private void ResetForm()
    {
        if (Meeting.MeetingId == 0) // Only reset if it's a new meeting
        {
            // Initialize a fresh Meeting object
            Meeting = new Meeting { MeetingDate = DateTime.Now };
            MeetingTime = DateTime.Now.TimeOfDay;
            SelectedLocation = null;
        }
    }
}