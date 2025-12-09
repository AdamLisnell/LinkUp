using Informatics.MauiKompisen.Interfaces;
using Informatics.MauiKompisen.Models;
using CommunityToolkit.Mvvm.Input;
using System.Collections.ObjectModel;
using Informatics.MauiKompisen.Pages;
using CommunityToolkit.Mvvm.ComponentModel;

namespace Informatics.MauiKompisen.ViewModels;

public partial class EventsViewModel : BaseViewModel
{
    private readonly IEventService _eventService;
    private List<Event> _allEvents = new List<Event>();
    private int _pageSize = 10;
    private int _currentPage = 0;

    public ObservableCollection<Event> Events { get; } = new();

    [ObservableProperty]
    private bool hasNextPage;

    [ObservableProperty]
    private bool hasPreviousPage;

    [ObservableProperty]
    private string paginationText;

    public EventsViewModel(IEventService eventService)
    {
        _eventService = eventService;
        Title = "Events";

        RefreshCommand = new AsyncRelayCommand(LoadEventsAsync);
        OpenEventDetailsCommand = new RelayCommand<int>(OpenEventDetails);
        OpenAddEventCommand = new RelayCommand(OpenAddEvent);
        NextPageCommand = new RelayCommand(NextPage, () => HasNextPage);
        PreviousPageCommand = new RelayCommand(PreviousPage, () => HasPreviousPage);
    }

    public IAsyncRelayCommand RefreshCommand { get; }
    public IRelayCommand<int> OpenEventDetailsCommand { get; }
    public IRelayCommand OpenAddEventCommand { get; }
    public IRelayCommand NextPageCommand { get; }
    public IRelayCommand PreviousPageCommand { get; }

    private async Task LoadEventsAsync()
    {
        if (IsBusy) return;

        try
        {
            IsBusy = true;
            _currentPage = 0;
            
           _allEvents = (await _eventService.GetEventsAsync())
            .OrderBy(e => e.EventName) // Sort by name (A-Z)
            .ToList();
            UpdatePagedEvents();
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error loading events: {ex.Message}");
            await Shell.Current.DisplayAlert("Error", "Failed to load events.", "OK");
        }
        finally
        {
            IsBusy = false;
        }
    }

    private void UpdatePagedEvents()
    {
        Events.Clear();
        
        var pagedEvents = _allEvents
            .Skip(_currentPage * _pageSize)
            .Take(_pageSize)
            .ToList();
            
        foreach (var evt in pagedEvents)
        {
            Events.Add(evt);
        }
        
        // Update pagination state
        HasNextPage = (_currentPage + 1) * _pageSize < _allEvents.Count;
        HasPreviousPage = _currentPage > 0;
        
        int startItem = _currentPage * _pageSize + 1;
        int endItem = Math.Min(startItem + pagedEvents.Count - 1, _allEvents.Count);
        PaginationText = $"Showing {startItem}-{endItem} of {_allEvents.Count}";
        
        // Notify command can execute changed
        (NextPageCommand as RelayCommand)?.NotifyCanExecuteChanged();
        (PreviousPageCommand as RelayCommand)?.NotifyCanExecuteChanged();
    }

    private void NextPage()
    {
        if (HasNextPage)
        {
            _currentPage++;
            UpdatePagedEvents();
        }
    }

    private void PreviousPage()
    {
        if (HasPreviousPage)
        {
            _currentPage--;
            UpdatePagedEvents();
        }
    }

    private void OpenAddEvent() => OpenEventDetails(-1);

    private async void OpenEventDetails(int eventId)
    {
        await Shell.Current.GoToAsync($"{nameof(EventDetailsPage)}?EventId={eventId}");
    }
}