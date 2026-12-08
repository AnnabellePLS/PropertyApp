using PropertyApp.Model;
using System.Windows.Input;

namespace PropertyApp.ViewModel
{
    public class DetailsViewModel : BaseViewModel
    {
        public Property SelectedProperty { get; set; }

        public ICommand CloseCommand => new Command(() =>
        {
            Application.Current.MainPage.Navigation.PopAsync();
        });
    }
}
