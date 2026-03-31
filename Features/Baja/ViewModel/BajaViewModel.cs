using AppDeposito.Core.Models;
using AppDeposito.Features.Baja.Models;
using AppDeposito.Features.Baja.Services;
using AppDeposito.Features.Controlar.Models;
using AppDeposito.Features.Mensajes;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Microsoft.Extensions.Logging;
using System.Collections.ObjectModel;
using System.Linq;


namespace AppDeposito.Features.Baja.ViewModel
{
    public partial class BajaViewModel : ObservableObject
    {
        public readonly IBajaService _bajaService;
        private readonly IAudioPlayer _audioPlayer;
        private readonly ILogger<BajaViewModel> _logger;
        private readonly ICustomModalService _customModalService;
        public Action? FocusBultoAction { get; set; }
        public BajaViewModel(ICustomModalService customModalService, IAudioPlayer audioPlayer,
            ILogger<BajaViewModel> logger, IBajaService bajaService)
        {
            _bajaService = bajaService;
            _audioPlayer = audioPlayer;
            Bultos = new ObservableCollection<BultoDTO>();
            Bultos.CollectionChanged += (s, e) =>
            {
                OnPropertyChanged(nameof(TotalItems));
            };
            _logger = logger;
            _customModalService = customModalService;

        }

        //LABEL BULTO
        [ObservableProperty]
        private bool mostrarBulto = false;
        [ObservableProperty]
        private string bulto;
        private bool _procesandoBulto = false;
        [ObservableProperty]
        private bool bultoHabilitado = false;
        //TABLA DE BULTOS
        [ObservableProperty]
        private ObservableCollection<BultoDTO> bultos;
        public int TotalItems => Bultos?.Count ?? 0;
        [ObservableProperty]
        private bool tablaVisible = false;

        [ObservableProperty]
        private bool isLoadingVisible;

        [ObservableProperty]
        private BultoDTO? bultoSeleccionado;


        [RelayCommand]
        public async Task ObtenerBulto()
        {
            if (_procesandoBulto)
                return;
            _procesandoBulto = true;
            try
            {
                if (string.IsNullOrWhiteSpace(Bulto))
                    return;
                var encontrado = Bultos.FirstOrDefault(b => b.Codigo.ToString() == Bulto);
                if (encontrado != null)
                {
                    _audioPlayer.PlaySound("fail.wav");
                    await _customModalService.Mostrar("ERROR", $"El bulto {Bulto} ya fue cargado.");
                    Bulto = string.Empty;
                    return;
                }
                var bulto = await _bajaService.GetBulto(Bulto);

                Bultos.Add(bulto);
                TablaVisible = true;

                OnPropertyChanged(nameof(TotalItems));

                _audioPlayer.PlaySound("successed.mp3");
                Bulto = string.Empty;
            }
            catch (Exception ex)
            {
                _audioPlayer.PlaySound("fail.wav");
                Bulto = string.Empty;
                await _customModalService.Mostrar("ERROR", ex.Message);
                return;
            }
            finally
            {
                FocusBultoAction?.Invoke();
                _procesandoBulto = false;
            }
        }

        [RelayCommand]
        private async Task CierreBaja()
        {
            try
            {
                if (Bultos == null || !Bultos.Any())
                    return;
                IsLoadingVisible = true;
                await _bajaService.CierreBaja(Bultos);
                _audioPlayer.PlaySound("exito.mp3");
                DeleteAll();
            }
            catch (Exception ex)
            {
                _audioPlayer.PlaySound("fail.wav");
                await _customModalService.Mostrar("ERROR", ex.Message);
            }
            finally
            {
                IsLoadingVisible = false;
            }
        }


        [RelayCommand]
        private async Task MenuVolverAsync()
        {
            try
            {
                if (Bultos.Count > 0)
                {
                    _audioPlayer.PlaySound("alert.mp3");
                    bool salir = await _customModalService.Confirmacion(
                        "ATENCIÓN",
                        "Si vuelve al menú perderá toda la carga realizada.\n\n¿Desea Salir?");
                    if (!salir)
                    {
                        return;
                    }
                }
                DeleteAll();
                await Shell.Current.GoToAsync("..");
            }
            catch (Exception ex)
            {
                _audioPlayer.PlaySound("fail.wav");
                await _customModalService.Mostrar("ERROR", ex.Message);
            }
        }

        [RelayCommand]
        private async Task Vaciar()
        {
            try
            {
                if (Bultos.Count > 0)
                {
                    _audioPlayer.PlaySound("alert.mp3");
                    bool salir = await _customModalService.Confirmacion(
                        "ATENCIÓN",
                        "Hay datos cargados\n\n¿Deseas Eliminarlos?");
                    if (!salir)
                    {
                        return;
                    }
                    Vibration.Default.Vibrate(TimeSpan.FromMilliseconds(60));
                    DeleteAll();
                }
            }
            catch (Exception ex)
            {
                _audioPlayer.PlaySound("fail.wav");
                await _customModalService.Mostrar("ERROR", ex.Message);
            }
        }

        partial void OnBultoSeleccionadoChanged(BultoDTO? value)
        {
            if (value == null)
                return;
            _ = ProcesarSeleccionAsync(value);
        }

        private async Task ProcesarSeleccionAsync(BultoDTO value)
        {
            try
            {
                bool delete = await _customModalService.Confirmacion(
                    "ATENCIÓN",
                    $"Bulto seleccionado: {value.Codigo}\n\n¿Deseas eliminarlo?"
                );
                if (!delete)
                {
                    BultoSeleccionado = null;
                    return;
                }

                if (Bultos.Contains(value))
                {
                    Bultos.Remove(value);
                }

                BultoSeleccionado = null;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error procesando selección de bulto");
            }
        }

        public void DeleteAll()
        {
            Bulto = string.Empty;
            TablaVisible = false;
            FocusBultoAction?.Invoke();
            Bultos.Clear();
            _procesandoBulto = false; 
        }

    }
}
