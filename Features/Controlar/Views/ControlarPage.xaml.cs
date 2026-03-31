using AppDeposito.Control;
using AppDeposito.Features.Controlar.ViewModel;

namespace AppDeposito.Features.Controlar.Views;

public partial class ControlarPage : BasePage
{
    private ControlarViewModel ViewModel;
    public ControlarPage(ControlarViewModel vm)
	{
		InitializeComponent();
        BindingContext = ViewModel = vm;
        vm.FocusUbicacionAction = () =>
        {
            MainThread.BeginInvokeOnMainThread(() => entryUbicacion.Focus());
        };
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await Task.Delay(120);
        entryUbicacion.Focus();
    }

    private async void entryUbicacion_EnterPressed(object sender, EventArgs e)
    {
        await ViewModel.BuscarBultos();
        if (ViewModel.MostrarBulto)
            entryBulto.Focus();
    }   

    private async void entryBulto_EnterPressed(object sender, EventArgs e)
    {
        await ViewModel.ControlBulto();
        entryBulto.Focus();
    }

}