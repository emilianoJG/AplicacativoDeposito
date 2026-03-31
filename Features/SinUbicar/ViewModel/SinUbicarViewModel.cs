using AppDeposito.Core.Models;
using AppDeposito.Features.Mensajes;
using AppDeposito.Features.SinUbicar.Models;
using AppDeposito.Features.SinUbicar.Services;
using AppDeposito.Features.SinUbicar.Views;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Microsoft.Extensions.Logging;
using System.Collections.ObjectModel;
using System.Linq;

namespace AppDeposito.Features.SinUbicar.ViewModel
{
    public partial class SinUbicarViewModel : ObservableObject
    {
        private readonly ISinUbicarService _sinUbicarService;
        private readonly ICustomModalService _customModalService;
        private readonly IAudioPlayer _audioPlayer;
        private readonly ILogger<SinUbicarViewModel> _logger;
        public Action? FocusUbicacionAction { get; set; }
        public event Action? FocusMarcaRequested;
        public event Action? FocusFechaRequested;
        public event Action? FocusBultoRequested;
        public event Action? FocusNewUbicacionRequested;
        public SinUbicarViewModel(ICustomModalService customModalService, IAudioPlayer audioPlayer,
            ILogger<SinUbicarViewModel> logger, ISinUbicarService sinUbicarService)
        {
            _customModalService = customModalService;
            Bultos = new ObservableCollection<BultoSinUbicar>();
            Bultos.CollectionChanged += (s, e) =>
            {
                OnPropertyChanged(nameof(TotalItems));
            };
            _audioPlayer = audioPlayer;
            _logger = logger;
            _sinUbicarService = sinUbicarService;
        }

        //LABEL UBICACION
        [ObservableProperty]
        private string? ubicacion;
        [ObservableProperty]
        private bool ubicacionHabilitado = true;
        
        //LISTADO DE MARCAS
        [ObservableProperty]
        private ObservableCollection<string> marcas = new();
        [ObservableProperty]
        private bool marcasVisible = false;
        [ObservableProperty]
        private string? marcaSeleccionada;
        [ObservableProperty]
        private bool siguienteVisible = false;
        [ObservableProperty]
        private bool marcaHabilitado = true;
        
        //LISTADO DE FECHAS
        [ObservableProperty]
        private ObservableCollection<DateTime> fechas = new();
        [ObservableProperty]
        private bool fechaVisible = false;
        [ObservableProperty]
        //private DateTime? fechaSeleccionada;
        //[ObservableProperty]
        private bool siguienteFVisible = false;
        [ObservableProperty]
        private bool fechaHabilitado = true;
        public ObservableCollection<object> FechasSeleccionadas { get; set; } = new();
        public string TextoFechasSeleccionadas =>
            FechasSeleccionadas.Any()
                ? $"{FechasSeleccionadas.Count} fecha(s)"
                : "Sin selección";

        //LABEL BULTO
        [ObservableProperty]
        private bool mostrarBulto = false;
        [ObservableProperty]
        private string bulto;
        [ObservableProperty]
        private bool bultoHabilitado = false;
        //TABLA DE BULTOS
        [ObservableProperty]
        private ObservableCollection<BultoSinUbicar> bultos;
        public int TotalItems => Bultos?.Count ?? 0;        
        [ObservableProperty]
        private bool tablaVisible = false;
        [ObservableProperty]
        private ObservableCollection<int> bultosSeleccionados = new();

        //LABEL NEW UBICACION
        [ObservableProperty]
        private string? newUbicacion;
        [ObservableProperty]
        private bool newUbicacionVisible = false;

        [ObservableProperty]
        private bool isLoadingVisible;


        [RelayCommand]
        public async Task ObtenerMarcas()
        {
            try
            {
                string raw = Ubicacion?.Trim() ?? "";
                string ubicacion = new string(raw.Where(char.IsLetterOrDigit).ToArray());
                var filtros = new Filtros
                {
                    Posicion = ubicacion
                };
                var marcas = await _sinUbicarService.ObtenerMarcas(filtros);
                if (marcas == null || marcas.Count == 0)
                {
                    _audioPlayer.PlaySound("fail.wav");
                    await _customModalService.Mostrar("ERROR", "No se encontraron marcas para esta posición.");
                    Ubicacion = string.Empty;
                    return;
                }

                Marcas.Clear();
                _audioPlayer.PlaySound("ok.wav");
                foreach (var m in marcas)
                    Marcas.Add(m);
                MarcasVisible = true;
                MarcaHabilitado = true;
                SiguienteVisible = true;
                UbicacionHabilitado = false;
                FocusMarcaRequested?.Invoke();
            }
            catch (Exception ex)
            {
                _audioPlayer.PlaySound("fail.wav");
                await _customModalService.Mostrar("ERROR", ex.Message);
                Ubicacion = string.Empty;
            }
        }

       [RelayCommand]
        private async Task SelectMarca()
        {
            Vibration.Default.Vibrate(TimeSpan.FromMilliseconds(150));
            try
            {
                if (string.IsNullOrWhiteSpace(MarcaSeleccionada))
                {
                    _audioPlayer.PlaySound("alert.wav");
                    await _customModalService.Mostrar("ATENCIÓN", "Debe seleccionar una marca para continuar.");
                    return;
                }
                var filtros = new Filtros
                {
                    Posicion = Ubicacion,
                    Marca = MarcaSeleccionada
                };
                var fechas = await _sinUbicarService.ObtenerFechas(filtros);

                Fechas.Clear();
                SiguienteVisible = false;
                _audioPlayer.PlaySound("ok.wav");
                foreach (var f in fechas)
                    if (DateTime.TryParse(f, out var dt))
                        Fechas.Add(dt);
                FechaVisible = true;
                MarcaHabilitado = false;
                FechaHabilitado = true;
                SiguienteFVisible = true;
                //FocusFechaRequested?.Invoke();
                await AbrirSelectorFechas();
            }
            catch (Exception ex)
            {
                _audioPlayer.PlaySound("fail.wav");
                await _customModalService.Mostrar("ERROR", ex.Message);
            }
        }

        [RelayCommand]
        private async Task AbrirSelectorFechas()
        {
            if (Fechas == null || Fechas.Count == 0)
                return;

            var modal = new SelectorFechas(Fechas, FechasSeleccionadas);
            await Application.Current.MainPage.Navigation.PushModalAsync(modal);
            // 👇 esperar a que vuelva del modal
            await modal.Tcs.Task;
            // 👇 recién acá refrescás
            OnPropertyChanged(nameof(TextoFechasSeleccionadas));
        }


        [RelayCommand]
        private async Task SelectFecha()
        {
            Vibration.Default.Vibrate(TimeSpan.FromMilliseconds(150));
            try
            {
                if (FechasSeleccionadas == null || FechasSeleccionadas.Count == 0)
                {
                    _audioPlayer.PlaySound("alert.wav");
                    await _customModalService.Mostrar("ATENCIÓN", "Debe seleccionar al menos una fecha.");
                    return;
                }

                var fechas = FechasSeleccionadas.Cast<DateTime>().ToList();

                var filtros = new Filtros
                {
                    Posicion = Ubicacion,
                    Marca = MarcaSeleccionada,
                    Fechas_Ingr = fechas
                };

                var lista = await _sinUbicarService.ObtenerBultos(filtros);

                FechaHabilitado = false;
                SiguienteFVisible = false;
                MostrarBulto = true;
                TablaVisible = true;
                BultoHabilitado = true;

                FocusBultoRequested?.Invoke();

                Bultos.Clear();
                foreach (var item in lista)
                    Bultos.Add(item);
            }
            catch (Exception ex)
            {
                _audioPlayer.PlaySound("fail.wav");
                await _customModalService.Mostrar("ERROR", ex.Message);
            }
        }

        /*[RelayCommand]
        private async Task SelectFecha()
        {
            Vibration.Default.Vibrate(TimeSpan.FromMilliseconds(150));
            try
            {
                if (string.IsNullOrWhiteSpace(FechaSeleccionada.ToString()))
                {
                    _audioPlayer.PlaySound("alert.wav");
                    await _customModalService.Mostrar("ATENCIÓN", "Debe seleccionar una fecha para continuar.");
                    return;
                }
                var filtros = new Filtros
                {
                    Posicion = Ubicacion,
                    Marca = MarcaSeleccionada,
                    Fecha_Ingr = FechaSeleccionada
                };
                var lista = await _sinUbicarService.ObtenerBultos(filtros);                
                FechaHabilitado = false;
                SiguienteFVisible = false;
                MostrarBulto = true;
                TablaVisible = true;
                BultoHabilitado = true;
                FocusBultoRequested?.Invoke();
                foreach (var item in lista)
                    Bultos.Add(item);
            }
            catch (Exception ex)
            {
                _audioPlayer.PlaySound("fail.wav");
                await _customModalService.Mostrar("ERROR", ex.Message);
            }
        }*/

        [RelayCommand]
        public async Task BuscarBulto()
        {
            try
            {
                if (string.IsNullOrWhiteSpace(Bulto))
                    return;
                var encontrado = Bultos.FirstOrDefault(b => b.Codigo.ToString() == Bulto);
                if (encontrado != null)
                {
                    _audioPlayer.PlaySound("ok.wav");
                    encontrado.ColorFondo = Colors.Green;
                    if (!BultosSeleccionados.Contains(encontrado.Codigo.Value))
                        BultosSeleccionados.Add(encontrado.Codigo.Value);
                    Bulto = string.Empty;
                    //BultoHabilitado = false;                    
                    return;
                }
                else
                {
                    _audioPlayer.PlaySound("fail.wav");
                    Bulto = string.Empty;
                    await _customModalService.Mostrar("ERROR", $"El Bulto {Bulto} no se encuentra en la tabla.");                    
                    FocusBultoRequested?.Invoke();
                    return;
                }
            }
            catch (Exception ex)
            {
                _audioPlayer.PlaySound("fail.wav");
                await _customModalService.Mostrar("ERROR", ex.Message);
                return;
            }
        }

        [RelayCommand]
        public async Task SelectFinalizar()
        {
            try
            {
                if(BultosSeleccionados.Count > 0)
                {
                    BultoHabilitado = false;
                    Bulto = string.Empty;
                    NewUbicacionVisible = true;
                    FocusNewUbicacionRequested?.Invoke();
                }
                else
                {
                    _audioPlayer.PlaySound("alert.wav");
                    await _customModalService.Mostrar("ATENCIÓN", "Debe seleccionar un Bulto para finalizar.");
                    return;
                }
                
            }
            catch (Exception ex)
            {
                _audioPlayer.PlaySound("fail.wav");
                await _customModalService.Mostrar("ERROR", ex.Message);
                return;
            }
        }


        [RelayCommand]
        public async Task Reubicar()
        {
            try
            {                
                _audioPlayer.PlaySound("alert.mp3");
                bool salir = await _customModalService.Confirmacion(
                    "ATENCIÓN",
                    $"Esta por reubicar el Bulto {Bulto} en la Posición: {NewUbicacion}\n\n¿Desea continuar?");
                if (!salir)
                {
                    return;
                }
                IsLoadingVisible = true;
                var datosReubicar = new CierreSinUbicarRequest
                {
                    PosicionSeleccionada = NewUbicacion,
                    Bulto = BultosSeleccionados.ToList()
                };
                await _sinUbicarService.CerrarSinUbicar(datosReubicar);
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

       //Boton vaciar datos
       [RelayCommand]
        private async Task Vaciar()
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
            Bulto = string.Empty;
            NewUbicacion = string.Empty;
            MarcasVisible = false;
            SiguienteVisible = false;
            FechaVisible = false;
            UbicacionHabilitado = true;
            MostrarBulto = false;
            TablaVisible = false;
            NewUbicacionVisible = false;
            BultosSeleccionados.Clear();
            FechasSeleccionadas.Clear();
            OnPropertyChanged(nameof(TextoFechasSeleccionadas));
            FocusUbicacionAction?.Invoke();
            Marcas.Clear();
            Fechas.Clear();
            Bultos.Clear();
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


    }
}
