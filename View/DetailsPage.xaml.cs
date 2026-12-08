using PropertyApp.Model;
using PropertyApp.ViewModel;

namespace PropertyApp.View;

public partial class DetailsPage : ContentPage
{
    public DetailsPage(Property SelectedProperty)
    {
        InitializeComponent();
        var viewModel = new DetailsViewModel() { SelectedProperty = SelectedProperty };
        this.BindingContext = viewModel;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();

        PopView.TranslationY = 200;
        PopView.Opacity = 0;
        SideView.TranslationX = 100;
        SideView.Opacity = 0;

        await Task.WhenAll(
            PopView.TranslateTo(0, 0, 500, Easing.CubicOut),
            PopView.FadeTo(1, 500),
            SideView.TranslateTo(0, 0, 600, Easing.CubicOut),
            SideView.FadeTo(1, 600)
        );
    }
}
