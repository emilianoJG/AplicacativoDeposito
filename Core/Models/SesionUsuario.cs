
namespace AppDeposito.Core.Models
{
    public class SesionUsuario
    {
        private static SesionUsuario _instancia;
        public static SesionUsuario Instancia => _instancia ??= new SesionUsuario();
        public int NumeroUsuario { get; set; }
        private SesionUsuario() { }
    }
}
