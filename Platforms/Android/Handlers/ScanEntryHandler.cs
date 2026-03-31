using Android.Runtime;
using Microsoft.Maui.Handlers;
using AppDeposito.Control;

namespace AppDeposito.Platforms.Android.Handlers
{
    public class ScanEntryHandler : EntryHandler
    {

        //FUNCION DE CONTROL DE ENTER PARA LECTOR DE LOS DISPOSITIVOS
        protected override global::AndroidX.AppCompat.Widget.AppCompatEditText CreatePlatformView()
        {
            var editText = base.CreatePlatformView();

            editText.SetOnKeyListener(new KeyListener((view, keyCode, keyEvent) =>
            {
                if (keyEvent.Action == global::Android.Views.KeyEventActions.Up &&
                    keyCode == global::Android.Views.Keycode.Enter)
                {
                    (VirtualView as ScanEntry)?.RaiseEnterPressed();
                    return true;
                }
                return false;
            }));

            return editText;
        }

        protected override void DisconnectHandler(global::AndroidX.AppCompat.Widget.AppCompatEditText platformView)
        {
            platformView.SetOnKeyListener(null);
            base.DisconnectHandler(platformView);
        }

        private class KeyListener : Java.Lang.Object, global::Android.Views.View.IOnKeyListener
        {
            private readonly Func<global::Android.Views.View, global::Android.Views.Keycode, global::Android.Views.KeyEvent, bool> _callback;

            public KeyListener(Func<global::Android.Views.View, global::Android.Views.Keycode, global::Android.Views.KeyEvent, bool> callback)
            {
                _callback = callback;
            }
            public bool OnKey(global::Android.Views.View v, [GeneratedEnum] global::Android.Views.Keycode keyCode, global::Android.Views.KeyEvent e)
            {
                return _callback(v, keyCode, e);
            }
        }
    }
}
