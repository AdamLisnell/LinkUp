using Informatics.MauiKompisen.Interfaces;
using Informatics.MauiKompisen.Models;
using CommunityToolkit.Mvvm.Input;
using System.Collections.ObjectModel;
using Informatics.MauiKompisen.Pages;
using CommunityToolkit.Mvvm.ComponentModel;

namespace Informatics.MauiKompisen.ViewModels;

public partial class FriendsViewModel : BaseViewModel
{
    private readonly IFriendService _friendService;
    private List<Friend> _allFriends = new List<Friend>();
    private int _pageSize = 10;
    private int _currentPage = 0;

    public ObservableCollection<Friend> Friends { get; } = new();

    [ObservableProperty]
    private bool hasNextPage;

    [ObservableProperty]
    private bool hasPreviousPage;

    [ObservableProperty]
    private string paginationText;

    public FriendsViewModel(IFriendService friendService)
    {
        _friendService = friendService;
        Title = "Friends";

        RefreshCommand = new AsyncRelayCommand(LoadFriendsAsync);
        OpenFriendDetailsCommand = new RelayCommand<int>(OpenFriendDetails);
        OpenAddFriendCommand = new RelayCommand(OpenAddFriend);
        NextPageCommand = new RelayCommand(NextPage, () => HasNextPage);
        PreviousPageCommand = new RelayCommand(PreviousPage, () => HasPreviousPage);
    }

    public IAsyncRelayCommand RefreshCommand { get; }
    public IRelayCommand<int> OpenFriendDetailsCommand { get; }
    public IRelayCommand OpenAddFriendCommand { get; }
    public IRelayCommand NextPageCommand { get; }
    public IRelayCommand PreviousPageCommand { get; }

    private async Task LoadFriendsAsync()
    {
        if (IsBusy) return;

        try
        {
            IsBusy = true;
            _currentPage = 0;
            
           _allFriends = (await _friendService.GetFriendsAsync())
            .OrderBy(f => f.FriendName) // Sort by name (A-Z)
            .ToList();
            UpdatePagedFriends();
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error loading friends: {ex.Message}");
            await Shell.Current.DisplayAlert("Error", "Failed to load friends.", "OK");
        }
        finally
        {
            IsBusy = false;
        }
    }

    private void UpdatePagedFriends()
    {
        Friends.Clear();
        
        var pagedFriends = _allFriends
            .Skip(_currentPage * _pageSize)
            .Take(_pageSize)
            .ToList();
            
        foreach (var friend in pagedFriends)
        {
            Friends.Add(friend);
        }
        
        // Update pagination state
        HasNextPage = (_currentPage + 1) * _pageSize < _allFriends.Count;
        HasPreviousPage = _currentPage > 0;
        
        int startItem = _currentPage * _pageSize + 1;
        int endItem = Math.Min(startItem + pagedFriends.Count - 1, _allFriends.Count);
        PaginationText = $"Showing {startItem}-{endItem} of {_allFriends.Count}";
        
        // Notify command can execute changed
        (NextPageCommand as RelayCommand)?.NotifyCanExecuteChanged();
        (PreviousPageCommand as RelayCommand)?.NotifyCanExecuteChanged();
    }

    private void NextPage()
    {
        if (HasNextPage)
        {
            _currentPage++;
            UpdatePagedFriends();
        }
    }

    private void PreviousPage()
    {
        if (HasPreviousPage)
        {
            _currentPage--;
            UpdatePagedFriends();
        }
    }

    private void OpenAddFriend() => OpenFriendDetails(-1);

    private async void OpenFriendDetails(int friendId)
    {
        await Shell.Current.GoToAsync($"{nameof(FriendDetailsPage)}?FriendId={friendId}");
    }
}