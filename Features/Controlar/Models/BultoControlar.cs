
using AppDeposito.Core.Models;
using CommunityToolkit.Mvvm.ComponentModel;

namespace AppDeposito.Features.Controlar.Models
{
    public partial class BultoControlar : ObservableObject
    {
        public Bulto Bultos { get; set; } = new();
        // Para resaltar seleccionado (verde)
        [ObservableProperty]
        private bool esSeleccionado;

        // Para resaltar agregado manualmente (rojo)
        [ObservableProperty]
        private bool esAgregado;

        // Para resaltar agregado manualmente (rojo)
        [ObservableProperty]
        private bool esFaltante;
                
        public Color ColorFondo =>
        EsSeleccionado ? Colors.Green :
        EsAgregado ? Colors.Orange :
        EsFaltante ? Colors.Red :
        Colors.Transparent;
        partial void OnEsSeleccionadoChanged(bool value)
        {
            OnPropertyChanged(nameof(ColorFondo));
        }
        partial void OnEsAgregadoChanged(bool value)
        {
            OnPropertyChanged(nameof(ColorFondo));
        }
        partial void OnEsFaltanteChanged(bool value)
        {
            OnPropertyChanged(nameof(ColorFondo));
        }
    }
}
