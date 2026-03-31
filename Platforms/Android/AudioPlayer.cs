

using Android.Media;
using AppDeposito.Core.Models;

namespace AppDeposito.Platforms.Android
{
    public class AudioPlayer : IAudioPlayer
    {
        private MediaPlayer? _player;

        public void PlaySound(string filename)
        {
            var context = global::Android.App.Application.Context;

            int resourceId = context.Resources.GetIdentifier(
                Path.GetFileNameWithoutExtension(filename).ToLower(),
                "raw",
                context.PackageName
            );

            if (resourceId != 0)
            {
                _player?.Release();
                _player = MediaPlayer.Create(context, resourceId);
                _player?.Start();
            }
        }
    }
}
