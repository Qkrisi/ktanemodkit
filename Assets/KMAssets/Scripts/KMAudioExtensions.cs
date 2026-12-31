using UnityEngine;

namespace KModkit
{
    public static class KMAudioExtensions
    {
        public static KMAudio.KMAudioRef PlaySoundAtTransformWithRef(this KMAudio audio, string name, Transform transform, bool loop)
        {
            if (audio.HandlePlaySoundAtTransformWithRef != null)
            {
                return audio.HandlePlaySoundAtTransformWithRef(name, transform, loop);
            }
            return null;
        }
        
        public static KMAudio.KMAudioRef PlaySoundAtTransformWithRefNoLoop(this KMAudio audio, string name, Transform transform)
        {
            return audio.PlaySoundAtTransformWithRef(name, transform, false);
        }
    }
}