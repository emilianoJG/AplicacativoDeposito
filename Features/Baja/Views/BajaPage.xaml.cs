using AppDeposito.Control;
using AppDeposito.Features.Baja.ViewModel;
using System.Security.Cryptography;

namespace AppDeposito.Features.Baja.Views;

public partial class BajaPage : BasePage
{
    public BajaViewModel ViewModel;
    public BajaPage(BajaViewModel vm)
    {
        InitializeComponent();
        BindingContext = ViewModel = vm;
        vm.FocusBultoAction = () =>
        {
            MainThread.BeginInvokeOnMainThread(() => entryBulto.Focus());
        };
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await Task.Delay(120);
        entryBulto.Focus();
    }

    private async void entryBulto_EnterPressed(object sender, EventArgs e)
    {
        await ViewModel.ObtenerBulto();
    }

}