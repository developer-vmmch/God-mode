// EnvironmentalAmbienceAudio.cs — POWER UNKNOWN V0.7H
// CSVS IT Tech — Zero-Cost Looping Coastal Wind & Karaikadu City Ambience.

using UnityEngine;

namespace CSVS.GodMode.Audio
{
    public class EnvironmentalAmbienceAudio : MonoBehaviour
    {
        private AudioSource _ambientSource;

        private void Awake()
        {
            _ambientSource = gameObject.AddComponent<AudioSource>();
            _ambientSource.loop = true;
            _ambientSource.spatialBlend = 0f;
            _ambientSource.volume = 0.14f * ProceduralGameAudio.MasterVolume;
            _ambientSource.clip = CreateCoastalWindClip();
            _ambientSource.Play();
        }

        private void Update()
        {
            if (_ambientSource != null)
                _ambientSource.volume = 0.14f * ProceduralGameAudio.MasterVolume;
        }

        private static AudioClip CreateCoastalWindClip()
        {
            int sr = 16000;
            int samples = sr * 2;
            float[] data = new float[samples];
            float prev = 0f;
            for (int i = 0; i < samples; i++)
            {
                float white = (Random.value * 2f - 1f) * 0.25f;
                prev = prev * 0.94f + white * 0.06f; // Low-pass filtered coastal breeze
                float wave = Mathf.Sin(2f * Mathf.PI * 0.5f * (i / (float)sr)) * 0.35f + 0.65f;
                data[i] = prev * wave;
            }
            AudioClip clip = AudioClip.Create("Ambience_Karaikadu_Coast", samples, 1, sr, false);
            clip.SetData(data, 0);
            return clip;
        }
    }
}
