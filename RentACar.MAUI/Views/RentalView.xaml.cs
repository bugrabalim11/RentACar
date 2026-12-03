using RentACar.MAUI.ViewModels;

namespace RentACar.MAUI.Views;

public partial class RentalView : ContentPage
{
    private readonly RentalViewModel _viewModel;
    public RentalView(RentalViewModel viewModel)
    {
        InitializeComponent();
        _viewModel = viewModel;
        BindingContext = _viewModel;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        if(_viewModel.Offices.Count == 0)
        {
            await _viewModel.LoadOfficesAsync();
        }
    }
}