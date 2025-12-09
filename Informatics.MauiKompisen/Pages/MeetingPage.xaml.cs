using Informatics.MauiKompisen.ViewModels;

namespace Informatics.MauiKompisen.Pages;

public partial class MeetingPage : ContentPage
{
    public MeetingPage(MeetingsViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }
    
    protected override async void OnNavigatedTo(NavigatedToEventArgs args)
    {
        base.OnNavigatedTo(args);
        var viewModel = BindingContext as MeetingsViewModel;
        viewModel?.RefreshCommand.Execute(null);
    }
}