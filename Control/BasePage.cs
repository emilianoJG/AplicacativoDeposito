

namespace AppDeposito.Control
{
    public class BasePage : ContentPage
    {
        //Bloqueo de teclado
        protected override bool OnBackButtonPressed() => true;

        //Metodo de bloqueo en Buttons
        public async Task ExecuteOnceAsync(Button button, Func<Task> action)
        {
            if (button == null || action == null)
                return;

            try
            {
                button.IsEnabled = false;
                await action();
            }
            finally
            {
                button.IsEnabled = true;
            }
        }

        //Metodo de bloqueo en Frames (MENU)
        public async Task ExecuteTapOnceAsync(VisualElement element, Func<Task> action)
        {
            if (element == null || action == null)
                return;

            try
            {
                element.InputTransparent = true;
                await action();
            }
            finally
            {
                element.InputTransparent = false;
            }
        }

    }
}
