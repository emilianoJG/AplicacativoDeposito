namespace AppDeposito.Features.Baja.Models
{
    public class BajaRequest
    {
        public int Operador {  get; set; }
        public DateTime? Fecha { get; set; }
        public string? Hora { get; set; }
        public List<BultoDTO> Bultos { get; set; } = new();
    }
}
