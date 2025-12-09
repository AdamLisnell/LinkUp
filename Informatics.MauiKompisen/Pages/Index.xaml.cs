using Informatics.MauiKompisen.ViewModels;

namespace Informatics.MauiKompisen.Pages;

public partial class Index : ContentPage
{
    public Index(IndexViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        var viewModel = BindingContext as IndexViewModel;
        viewModel?.RefreshCommand.Execute(null);
    }
}

