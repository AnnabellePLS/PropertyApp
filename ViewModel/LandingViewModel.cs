using PropertyApp.Model;
using PropertyApp.View;
using System.Windows.Input;

namespace PropertyApp.ViewModel
{
    public class LandingViewModel : BaseViewModel
    {
        public List<string> Sections => new List<string> { "Trending", "Popular", "Buy" };

        public List<Property> Properties => PropertyRepo.AllProperties;

        public Property SelectedProperty { get; set; }

        public ICommand PropertySelected => new Command(obj =>
        {
            if (SelectedProperty != null)
            {
                Application.Current.MainPage.Navigation.PushAsync(new DetailsPage(SelectedProperty));
                SelectedProperty = null;
                OnPropertyChanged(nameof(SelectedProperty));
            }
        });
    }
}
