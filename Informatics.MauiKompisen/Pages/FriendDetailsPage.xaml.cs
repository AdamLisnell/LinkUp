using Informatics.MauiKompisen.ViewModels;

namespace Informatics.MauiKompisen.Pages;

[QueryProperty(nameof(FriendId), "FriendId")]
public partial class FriendDetailsPage : ContentPage
{
    private readonly FriendDetailsViewModel _viewModel;

    private int _friendId;
    public int FriendId
    {
        get => _friendId;
        set
        {
            _friendId = value;
            LoadFriendAsync(_friendId);
        }
    }

    public FriendDetailsPage(FriendDetailsViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = _viewModel = viewModel;
    }
    protected override async void OnNavigatedTo(NavigatedToEventArgs args)
    {
        base.OnNavigatedTo(args);

        if (_friendId > 0)
        {
            await LoadFriendAsync(_friendId);
        }
    }
    private async Task LoadFriendAsync(int friendId)
    {
        if (_viewModel != null)
        {
            await _viewModel.LoadFriendAsync(friendId);
        }
    }
}