using Informatics.MauiKompisen.Interfaces;
using Informatics.MauiKompisen.Models;
using Informatics.MauiKompisen.Pages;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System.Collections.ObjectModel;

namespace Informatics.MauiKompisen.ViewModels;

public partial class MeetingsViewModel : BaseViewModel
{
    private readonly IMeetingService _meetingService;
    private List<Meeting> _allMeetings = new List<Meeting>();
    private int _pageSize = 10;
    private int _currentPage = 0;
    
    public ObservableCollection<Meeting> Meetings { get; } = new();
    
    [ObservableProperty]
    private bool hasNextPage;

    [ObservableProperty]
    private bool hasPreviousPage;

    [ObservableProperty]
    private string paginationText;
    
    public MeetingsViewModel(IMeetingService meetingService)
    {
        _meetingService = meetingService;
        Title = "Meetings";
        
        RefreshCommand = new AsyncRelayCommand(LoadMeetingsAsync);
        OpenMeetingDetailsCommand = new RelayCommand<int>(OpenMeetingDetails);
        OpenAddMeetingCommand = new RelayCommand(OpenAddMeeting);
        NextPageCommand = new RelayCommand(NextPage, () => HasNextPage);
        PreviousPageCommand = new RelayCommand(PreviousPage, () => HasPreviousPage);
    }
    
    public IAsyncRelayCommand RefreshCommand { get; }
    public IRelayCommand<int> OpenMeetingDetailsCommand { get; }
    public IRelayCommand OpenAddMeetingCommand { get; }
    public IRelayCommand NextPageCommand { get; }
    public IRelayCommand PreviousPageCommand { get; }
    
    private async Task LoadMeetingsAsync()
    {
        if (IsBusy) return; // Prevent multiple calls
        
        try
        {
            IsBusy = true;
            _currentPage = 0;
            
            _allMeetings = (await _meetingService.GetMeetingsAsync())
            .Where(m => m.MeetingDate > DateTime.Now)
            .OrderBy(m => m.MeetingDate)
            .ToList();
            UpdatePagedMeetings();
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error loading meetings: {ex.Message}");
            await Shell.Current.DisplayAlert("Error", "Failed to load meetings.", "OK");
        }
        finally
        {
            IsBusy = false;
        }
    }
    
    private void UpdatePagedMeetings()
    {
        Meetings.Clear();
        
        var pagedMeetings = _allMeetings
            .Skip(_currentPage * _pageSize)
            .Take(_pageSize)
            .ToList();
            
        foreach (var meeting in pagedMeetings)
        {
            Meetings.Add(meeting);
        }
        
        // Update pagination state
        HasNextPage = (_currentPage + 1) * _pageSize < _allMeetings.Count;
        HasPreviousPage = _currentPage > 0;
        
        int startItem = _currentPage * _pageSize + 1;
        int endItem = Math.Min(startItem + pagedMeetings.Count - 1, _allMeetings.Count);
        PaginationText = $"Showing {startItem}-{endItem} of {_allMeetings.Count}";
        
        // Notify command can execute changed
        (NextPageCommand as RelayCommand)?.NotifyCanExecuteChanged();
        (PreviousPageCommand as RelayCommand)?.NotifyCanExecuteChanged();
    }
    
    private void NextPage()
    {
        if (HasNextPage)
        {
            _currentPage++;
            UpdatePagedMeetings();
        }
    }
    
    private void PreviousPage()
    {
        if (HasPreviousPage)
        {
            _currentPage--;
            UpdatePagedMeetings();
        }
    }
    
    private void OpenAddMeeting() => OpenMeetingDetails(-1);
    
    private async void OpenMeetingDetails(int id)
    {
        await Shell.Current.GoToAsync($"{nameof(MeetingDetailsPage)}?MeetingId={id}");
    }
} 