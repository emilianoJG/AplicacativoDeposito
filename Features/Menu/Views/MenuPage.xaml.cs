using AppDeposito.Control;
using AppDeposito.Core.Models;
using AppDeposito.Core.Services;

namespace AppDeposito.Features.Menu.Views;

public partial class MenuPage : BasePage
{
    private readonly IUpdateAppService _updateAppService;
    private bool _verificado = false;
    public MenuPage(IUpdateAppService updateAppService)
    {
        InitializeComponent();
        int numeroUsuario = SesionUsuario.Instancia.NumeroUsuario;
        //int[] usuariosPermitidos = { 123, 999 };
        lblUser.Text = $"User: {numeroUsuario}";
        lblVersion.Text = $"Versión {AppInfo.Current.VersionString}";
        _updateAppService = updateAppService;
        //FrameBaja.IsVisible = usuariosPermitidos.Contains(numeroUsuario);
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();       
        if (!_verificado)
        {
            _verificado = true;
            await VerificarActualizacionAlInicio();
        }
    }

    //CONTROLAR
    private async void IControlar_Clicked(Object sender, EventArgs e)
    {
        var frame = sender as Frame;
        await ExecuteTapOnceAsync(frame, async () =>
        {
            Vibration.Default.Vibrate(TimeSpan.FromMilliseconds(80));
            var frame = sender as Frame;
            if (frame != null)
            {
                await frame.ScaleTo(0.9, 50, Easing.CubicIn);
                await frame.ScaleTo(1.0, 100, Easing.BounceOut);
            }
            await Shell.Current.GoToAsync("Controlar");
        });
    }

    //SIN UBICAR
    private async void ISinUbicar_Clicked(Object sender, EventArgs e)
    {
        var frame = sender as Frame;
        await ExecuteTapOnceAsync(frame, async () =>
        {
            Vibration.Default.Vibrate(TimeSpan.FromMilliseconds(80));
            var frame = sender as Frame;
            if (frame != null)
            {
                await frame.ScaleTo(0.9, 50, Easing.CubicIn);
                await frame.ScaleTo(1.0, 100, Easing.BounceOut);
            }
            await Shell.Current.GoToAsync("SinUbicar");
        });
    }

    private async void IBaja_Clicked(Object sender, EventArgs e)
    {
        var frame = sender as Frame;
        await ExecuteTapOnceAsync(frame, async () =>
        {
            Vibration.Default.Vibrate(TimeSpan.FromMilliseconds(80));
            var frame = sender as Frame;
            if (frame != null)
            {
                await frame.ScaleTo(0.9, 50, Easing.CubicIn);
                await frame.ScaleTo(1.0, 100, Easing.BounceOut);
            }
            await Shell.Current.GoToAsync("Baja");
        });
    }

    private void OnSalirClicked(object sender, EventArgs e)
    {
        Android.OS.Process.KillProcess(Android.OS.Process.MyPid());
    }

    //Verifica si el apk alojado en iis es mas nuevo que el instalado
    private async Task VerificarActualizacionAlInicio()
    {
#if Debug
        return
#endif
        try
        {
            string versionActual = AppInfo.Current.VersionString;

            var resultado = await _updateAppService.VerificarActualizacionAsync(versionActual);
            if (resultado != null && resultado.HayNuevaVersion)
            {
                await Application.Current.MainPage.DisplayAlert(
                    "Actualización requerida",
                    "Hay una nueva versión disponible. Para continuar debes instalarla.",
                    "Actualizar");
                var uri = new Uri(resultado.LinkDescarga);
                var apkPath = Path.Combine(FileSystem.CacheDirectory, "actualizacion.apk");
                /*using (var client = new HttpClient())
                {
                    var data = await client.GetByteArrayAsync(uri);
                    File.WriteAllBytes(apkPath, data);
                }*/
                using var client = new HttpClient();
                using var response = await client.GetAsync(
                    uri,
                    HttpCompletionOption.ResponseHeadersRead
                );

                response.EnsureSuccessStatusCode();

                await using (var httpStream = await response.Content.ReadAsStreamAsync())
                await using (var fileStream = File.Create(apkPath))
                {
                    await httpStream.CopyToAsync(fileStream);
                }
#if ANDROID
                var context = Android.App.Application.Context;

                var file = new Java.IO.File(apkPath);
                file.SetReadable(true, false);

                var apkUri = AndroidX.Core.Content.FileProvider.GetUriForFile(
                    context,
                    $"{AppInfo.PackageName}.fileprovider",
                    file
                );

                var intent = new Android.Content.Intent(Android.Content.Intent.ActionView);
                intent.SetDataAndType(apkUri, "application/vnd.android.package-archive");
                intent.AddFlags(Android.Content.ActivityFlags.GrantReadUriPermission);
                intent.AddFlags(Android.Content.ActivityFlags.NewTask);

                context.StartActivity(intent);
#endif
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error en actualización: {ex.Message}");
        }
    }


}