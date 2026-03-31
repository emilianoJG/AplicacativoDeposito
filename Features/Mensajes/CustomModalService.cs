using AppDeposito.Features.Mensajes.Views;

namespace AppDeposito.Features.Mensajes
{
    public interface ICustomModalService
    {
        Task Mostrar(string titulo, string mensaje);
        Task<bool> Confirmacion(string titulo, string mensaje);
    }
    public class CustomModalService : ICustomModalService
    {
        public async Task Mostrar(string titulo, string mensaje)
        {
            Vibration.Default.Vibrate(TimeSpan.FromMilliseconds(200));
            var modal = new CustomModalPage(titulo, mensaje, false);
            await Shell.Current.Navigation.PushModalAsync(modal);

            // Espera a que el usuario cierre el modal (botón Aceptar)
            await modal.ResultadoAsync;
        }

        public async Task<bool> Confirmacion(string titulo, string mensaje)
        {
            Vibration.Default.Vibrate(TimeSpan.FromMilliseconds(800));
            var modal = new CustomModalPage(titulo, mensaje, true);
            await Shell.Current.Navigation.PushModalAsync(modal);

            // Espera A QUE termine el Pop y entonces devolverá el resultado
            return await modal.ResultadoAsync;
        }


    }
}
