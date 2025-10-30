using System.Threading.Tasks;

namespace DesafioLogin.Views;

public partial class CadastroPage : ContentPage
{
	public CadastroPage()
	{
		InitializeComponent();
	}

    private async void CancelarClicked(object sender, EventArgs e)

    {

        await Shell.Current.GoToAsync("..");

    }

}
