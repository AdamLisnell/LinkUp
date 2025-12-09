using Informatics.MauiKompisen.ViewModels;

namespace Informatics.MauiKompisen.Pages;
public partial class FriendPage : ContentPage
{
    public FriendPage(FriendsViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }
    protected override void OnAppearing()
    {
        base.OnAppearing();
        var viewModel = BindingContext as FriendsViewModel;
        viewModel?.RefreshCommand.Execute(null);
    }
}