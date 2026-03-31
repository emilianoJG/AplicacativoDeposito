using AppDeposito.Core.Models;
using CommunityToolkit.Mvvm.ComponentModel;

namespace AppDeposito.Features.SinUbicar.Models
{
    public partial class BultoSinUbicar : ObservableObject
    {
        //public Bulto Bultos { get; set; } = new();
        public string Articulo { get; set; }
        public int? Cantidad { get; set; }
        public int? Codigo { get; set; }
        public int? Codigo_Salida { get; set; }
        public string Fabrica { get; set; }
        public DateTime? Fecha_Salida { get; set; }
        public string Marca { get; set; }
        public bool? Perdido { get; set; }
        public string Posicion { get; set; }

        private Color _colorFondo = Colors.Transparent;
        public Color ColorFondo
        {
            get => _colorFondo;
            set => SetProperty(ref _colorFondo, value);
        }
    }
}
