using Microsoft.Maui.Controls;

namespace AppDeposito.Control
{
    public class ScanEntry : Entry
    {
        // FUNCION ENTER DE EL DISPOSITIVO
        public event EventHandler EnterPressed;
        internal void RaiseEnterPressed()
        {
            EnterPressed?.Invoke(this, EventArgs.Empty);
        }
    }

}
