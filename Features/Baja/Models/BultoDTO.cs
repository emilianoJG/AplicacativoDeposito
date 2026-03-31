using CommunityToolkit.Mvvm.ComponentModel;

namespace AppDeposito.Features.Baja.Models
{
    public class BultoDTO : ObservableObject
    {
        public string? Articulo { get; set; }
        public int? Cantidad { get; set; }
        public int? Codigo { get; set; }
        public string? Fabrica { get; set; }
        public string? Marca { get; set; }
        public bool? Perdido { get; set; }
        public string? Posicion { get; set; }

        /*private Color _colorFondo = Colors.Transparent;
        public Color ColorFondo
        {
            get => _colorFondo;
            set => SetProperty(ref _colorFondo, value);
        }*/
    }
}
