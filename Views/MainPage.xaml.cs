using Microsoft.Maui.Controls;
using DesafioLogin.Views;
namespace DesafioLogin
{
    public partial class MainPage : ContentPage
    {
        public MainPage()
        {
            InitializeComponent();
        }

        private async void CadastrarClicked(object sender, EventArgs e)
        {
           await Shell.Current.GoToAsync(nameof(CadastroPage));
        }
    }
}
