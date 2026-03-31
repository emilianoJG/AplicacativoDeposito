using AppDeposito.Control;
using AppDeposito.Core.Models;
using AppDeposito.Features.Login.Services;
using AppDeposito.Features.Mensajes;

namespace AppDeposito.Features.Login.Views;

public partial class LoginPage : BasePage
{
    private readonly ILoginService _loginService;
    private readonly ICustomModalService _customModalService;
    private readonly IAudioPlayer _audioPlayer;
    bool isLoadingVisible;
    public bool IsLoadingVisible
    {
        get => isLoadingVisible;
        set
        {
            if (isLoadingVisible != value)
            {
                isLoadingVisible = value;
                OnPropertyChanged(nameof(IsLoadingVisible));
            }
        }
    }
    public LoginPage(ILoginService loginService, ICustomModalService customModalService, IAudioPlayer audioPlayer)
    {
        InitializeComponent();
        BindingContext = this;        
        _loginService = loginService;
        _customModalService = customModalService;
        _audioPlayer = audioPlayer;
    }

    private async void Login(object sender, EventArgs e)
    {
        var button = sender as Button;
        await ExecuteOnceAsync(button, async () =>
        {
            
            var input = entryUsuario.Text?.Trim();
            if (string.IsNullOrWhiteSpace(input))
            {                
                _audioPlayer.PlaySound("alert.mp3");
                await _customModalService.Mostrar("ERROR", "Por favor ingrese un número de usuario");
                return;
            }
            if (!int.TryParse(input, out int numeroUsuario))
            {
                _audioPlayer.PlaySound("alert.mp3");
                await _customModalService.Mostrar("ATENCIÓN", "El número ingresado no es válido.");
                return;
            }
            IsLoadingVisible = true;
            try
            {
                var usuarioLogueado = await _loginService.Login(numeroUsuario);
                SesionUsuario.Instancia.NumeroUsuario = usuarioLogueado.Numero;

                await Shell.Current.GoToAsync("MenuPage");
            }
            catch (InvalidOperationException ex)
            {
                _audioPlayer.PlaySound("fail.wav");
                await _customModalService.Mostrar("ERROR", ex.Message);
            }
            catch (Exception ex)
            {
                _audioPlayer.PlaySound("fail.wav");
                await _customModalService.Mostrar("ERROR", "Error inesperado.");
            }
            finally
            {
                IsLoadingVisible = false;
            }
        });
    }


    private void entryUsuario_Loaded(object sender, EventArgs e) => entryUsuario.Focus();

    private void OnSalirClicked(object sender, EventArgs e)
    {
        Android.OS.Process.KillProcess(Android.OS.Process.MyPid());
    }


}