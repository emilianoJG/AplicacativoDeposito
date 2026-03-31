using AppDeposito.Control;
using AppDeposito.Features.SinUbicar.ViewModel;

namespace AppDeposito.Features.SinUbicar.Views;

public partial class SinUbicarPage : BasePage
{
    public SinUbicarViewModel ViewModel;
    public SinUbicarPage(SinUbicarViewModel vm)
    {
        InitializeComponent();
        BindingContext = ViewModel = vm;
        vm.FocusUbicacionAction = () =>
            MainThread.BeginInvokeOnMainThread(() => entryUbicacion.Focus());
        vm.FocusMarcaRequested += () =>
            MainThread.BeginInvokeOnMainThread(() => pickerMarca.Focus());
        /*vm.FocusFechaRequested += () =>
            MainThread.BeginInvokeOnMainThread(() => btnFechas.Focus());*/
        vm.FocusBultoRequested += () =>
            MainThread.BeginInvokeOnMainThread(() => entryBulto.Focus());
        vm.FocusNewUbicacionRequested += () =>
            MainThread.BeginInvokeOnMainThread(() => entryNewUbicacion.Focus());
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await Task.Delay(120);
        entryUbicacion.Focus();
    }

    private async void entryUbicacion_EnterPressed(object sender, EventArgs e)
    {
        await ViewModel.ObtenerMarcas();
    }

    private async void entryBulto_EnterPressed(object sender, EventArgs e)
    {
        await ViewModel.BuscarBulto();
    }

    private async void entryNewUbicacion_EnterPressed(object sender, EventArgs e)
    {
        await ViewModel.Reubicar();
    }



}