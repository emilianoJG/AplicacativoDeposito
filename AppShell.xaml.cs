using AppDeposito.Features.Baja.Views;
using AppDeposito.Features.Controlar.Views;
using AppDeposito.Features.Mensajes.Views;
using AppDeposito.Features.Menu.Views;
using AppDeposito.Features.SinUbicar.Views;

namespace AppDeposito
{
    public partial class AppShell : Shell
    {
        public AppShell()
        {
            InitializeComponent();
            Routing.RegisterRoute("MenuPage", typeof(MenuPage));
            Routing.RegisterRoute("Controlar", typeof(ControlarPage));
            Routing.RegisterRoute("Custommodal", typeof(CustomModalPage));
            Routing.RegisterRoute("SinUbicar", typeof(SinUbicarPage));
            Routing.RegisterRoute("Baja", typeof(BajaPage));
        }
    }
}
