using DesafioLogin.Views;
using Microsoft.Maui.Controls;

namespace DesafioLogin
{
    public partial class AppShell : Shell
    {
        public AppShell()
        {
            InitializeComponent();

           Routing.RegisterRoute(nameof(CadastroPage), typeof(CadastroPage));
        }
    }
}
