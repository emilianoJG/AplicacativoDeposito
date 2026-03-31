using AppDeposito.Core.Models;
using AppDeposito.Features.Controlar.Models;
using AppDeposito.Features.Controlar.Services;
using AppDeposito.Features.Mensajes;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Microsoft.Extensions.Logging;
using System.Collections.ObjectModel;
using System.Text.RegularExpressions;

namespace AppDeposito.Features.Controlar.ViewModel
{
    public partial class ControlarViewModel : ObservableObject
    {
        private readonly IControlarService _controlarService;
        private readonly ICustomModalService _customModalService;
        private readonly IAudioPlayer _audioPlayer;
        private readonly ILogger<ControlarViewModel> _logger;
        public Action? FocusUbicacionAction { get; set; }
        public ControlarViewModel(IControlarService controlarService, ICustomModalService customModalService,
            IAudioPlayer audioPlayer, ILogger<ControlarViewModel> logger)
        {
            _controlarService = controlarService;
            Bultos = new ObservableCollection<BultoControlar>();
            Bultos.CollectionChanged += (s, e) =>
            {
                OnPropertyChanged(nameof(TotalItems));
            };
            _customModalService = customModalService;
            _audioPlayer = audioPlayer;
            _logger = logger;
        }

        [ObservableProperty]
        private string ubicacion;

        [ObservableProperty]
        private string bulto;
        private bool _procesandoBulto = false;

        [ObservableProperty]
        private bool ubicacionHabilitado = true;

        [ObservableProperty]
        private ObservableCollection<BultoControlar> bultos;
        public int TotalItems => Bultos?.Count ?? 0;

        [ObservableProperty]
        private bool mostrarBulto;

        [ObservableProperty]
        private bool isLoadingVisible;

        [ObservableProperty]
        private bool mostrarVaciar;


        [RelayCommand]
        public async Task BuscarBultos()
        {
            try
            {
                string raw = Ubicacion?.Trim() ?? "";
                string ubic = new string(raw.Where(char.IsLetterOrDigit).ToArray());
                if (!Regex.IsMatch(ubic, @"^[0-9][A-Za-z][0-9]{5,}$"))
                {
                    _logger.LogError("Error en Posicion leida, Posicion: {Ubicacion}", ubic);
                    _audioPlayer.PlaySound("fail.wav");
                    await _customModalService.Mostrar("ATENCIÓN", "Formato de posicion inválido");
                    Ubicacion = string.Empty;
                    FocusUbicacionAction?.Invoke();
                    return;
                }
                IsLoadingVisible = true;
                MostrarBulto = false;
                Bultos.Clear();
                UbicacionHabilitado = false;
                var lista = await _controlarService.GetBultos(ubic);
                if (lista.Count == 0)
                {
                    _audioPlayer.PlaySound("alert.mp3");
                    bool agregar = await _customModalService.Confirmacion(
                    "ATENCIÓN",
                    $"En la Posición {ubic} no se encontraron bultos.\n¿Desea seguir y agregar?");
                    if (!agregar)
                    {
                        DeleteAll();
                        return;
                    }
                }
                _audioPlayer.PlaySound("ok.wav");
                foreach (var item in lista)
                Bultos.Add(item);
                MostrarBulto = true;
                UbicacionHabilitado = false;
            }
            catch (Exception ex)
            {
                _audioPlayer.PlaySound("fail.wav");
                DeleteAll();
                await _customModalService.Mostrar("ERROR", ex.Message);
            }
            finally
            {
                IsLoadingVisible = false;
            }
        }

        [RelayCommand]
        public async Task ControlBulto()
        {
            if (_procesandoBulto)
                return;

            _procesandoBulto = true;
            try
            {
                if (string.IsNullOrWhiteSpace(Bulto))
                    return;

                var encontrado = Bultos.FirstOrDefault(b => b.Bultos.Codigo.ToString() == Bulto);
                if (encontrado != null && encontrado.EsSeleccionado)
                {
                    _audioPlayer.PlaySound("fail.wav");
                    await _customModalService.Mostrar("ERROR", $"El bulto {Bulto} ya fue controlado previamente.");
                    Bulto = string.Empty;
                    return;
                }

                if (encontrado != null)
                {
                    _audioPlayer.PlaySound("ok.wav");
                    encontrado.EsSeleccionado = true;
                    encontrado.EsFaltante = false;
                    Bulto = string.Empty;
                    return;
                }

                _audioPlayer.PlaySound("alert.mp3");
                bool agregar = await _customModalService.Confirmacion(
                    "ATENCIÓN",
                    $"El bulto {Bulto} no existe en la lista.\n¿Desea agregarlo?");
                if (agregar)
                {
                    try
                    {
                        var nuevo = await _controlarService.AddBultoNew(Bulto);
                        _audioPlayer.PlaySound("successed.mp3");
                        Bultos.Add(nuevo);
                        Bulto = string.Empty;
                    }
                    catch (Exception ex)
                    {                        
                        await _customModalService.Mostrar("ERROR", ex.Message);
                        Bulto = string.Empty;
                    }
                }
                else
                {
                    Bulto = string.Empty;
                    return;
                }
            }
            catch (Exception ex)
            {
                _audioPlayer.PlaySound("fail.wav");
                await _customModalService.Mostrar("ERROR", ex.Message);
                Bulto = string.Empty;
                return;
            }
            finally
            {
                _procesandoBulto = false;
            }
        }

        //Boton Volver a menu
        [RelayCommand]
        private async Task MenuVolverAsync()
        {
            try
            {
                if (!string.IsNullOrWhiteSpace(Ubicacion) && Bultos.Count > 0)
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

        //Boton eliminar posicion buscada
        [RelayCommand]
        private async Task VaciarUbicacion()
        {
            try
            {
                if (!string.IsNullOrWhiteSpace(Ubicacion))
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

        public void DeleteAll()
        {
            Ubicacion = string.Empty;
            MostrarBulto = false;
            UbicacionHabilitado = true;
            FocusUbicacionAction?.Invoke();
            Bultos.Clear();
        }

        //Cierre control
        [RelayCommand]
        private async Task CierreControl()
        {
            try
            {
                if (Bultos == null || !Bultos.Any())
                    return;

                var bultosAgregados = Bultos
                    .Where(b => b.EsAgregado)
                    .ToList();

                if (bultosAgregados.Any())
                {
                    string codigos = string.Join(", ", bultosAgregados.Select(b => b.Bultos.Codigo));
                    bool ubicar = await _customModalService.Confirmacion(
                        "ATENCIÓN",
                        $"Registraste bultos que no son de esta ubicación… ¿Querés ubicarlos acá?\nCódigos: {codigos}"
                    );
                    if (!ubicar)
                    {
                        return;
                    }
                }

                var bultosPerdidos = Bultos
                    .Where(b => !b.EsAgregado && !b.EsSeleccionado)
                    .ToList();
                foreach (var b in bultosPerdidos)
                {
                    b.EsFaltante = true;
                }
                if (bultosPerdidos.Any())
                {
                    string codigos = string.Join(", ", bultosPerdidos.Select(b => b.Bultos.Codigo));
                    bool pasarPerdidos = await _customModalService.Confirmacion(
                        "ATENCIÓN",
                        $"Hay bultos que no encontraste… ¿Los querés pasar a perdidos?\nCódigos: {codigos}"
                    );
                    if (!pasarPerdidos)
                    {
                        return;
                    }
                }
                IsLoadingVisible = true;
                await _controlarService.CerrarControl(Bultos, Ubicacion);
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

    }
}
