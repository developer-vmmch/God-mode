// ProceduralGameAudio.cs — POWER UNKNOWN V0.6.1 (Phase 06.1H H6)
// CSVS IT Tech — Zero-Cost Procedural Sound Effects (Footsteps, Melee, Fictional Blaster, Reload).

using UnityEngine;

namespace CSVS.GodMode.Audio
{
    public class ProceduralGameAudio : MonoBehaviour
    {
        public static ProceduralGameAudio Instance { get; private set; }
        public static float MasterVolume { get; set; } = 0.7f;

        private AudioSource _sfxSource;
        private AudioClip _footstepClip;
        private AudioClip _meleeClip;
        private AudioClip _blasterClip;
        private AudioClip _reloadClip;

        private void Awake()
        {
            if (Instance != null && Instance != this) { Destroy(gameObject); return; }
            Instance = this;
            _sfxSource = gameObject.AddComponent<AudioSource>();
            _sfxSource.playOnAwake = false;
            _footstepClip = CreateNoiseBurst("SFX_Footstep", 0.08f, 0.25f, 180f);
            _meleeClip    = CreateNoiseBurst("SFX_Melee",    0.12f, 0.45f, 140f);
            _blasterClip  = CreateChirp("SFX_Blaster",       0.14f, 920f, 220f);
            _reloadClip   = CreateNoiseBurst("SFX_Reload",   0.06f, 0.30f, 600f);
        }

        public void PlayFootstep() => PlayClip(_footstepClip, 0.35f);
        public void PlayMelee()    => PlayClip(_meleeClip, 0.55f);
        public void PlayBlaster()  => PlayClip(_blasterClip, 0.50f);
        public void PlayReload()   => PlayClip(_reloadClip, 0.40f);

        private void PlayClip(AudioClip clip, float scale)
        {
            if (_sfxSource == null || clip == null) return;
            _sfxSource.PlayOneShot(clip, Mathf.Clamp01(MasterVolume * scale));
        }

        private static AudioClip CreateNoiseBurst(string name, float duration, float amp, float toneHz)
        {
            int sr = 22050;
            int samples = Mathf.Max(64, Mathf.RoundToInt(sr * duration));
            float[] data = new float[samples];
            for (int i = 0; i < samples; i++)
            {
                float t = i / (float)samples;
                float env = 1f - t;
                float tone = Mathf.Sin(2f * Mathf.PI * toneHz * (i / (float)sr));
                float noise = (Random.value * 2f - 1f) * 0.5f;
                data[i] = (tone * 0.5f + noise) * env * amp;
            }
            AudioClip clip = AudioClip.Create(name, samples, 1, sr, false);
            clip.SetData(data, 0);
            return clip;
        }

        private static AudioClip CreateChirp(string name, float duration, float fStart, float fEnd)
        {
            int sr = 22050;
            int samples = Mathf.Max(64, Mathf.RoundToInt(sr * duration));
            float[] data = new float[samples];
            float phase = 0f;
            for (int i = 0; i < samples; i++)
            {
                float t = i / (float)samples;
                float freq = Mathf.Lerp(fStart, fEnd, t);
                phase += 2f * Mathf.PI * freq / sr;
                data[i] = Mathf.Sin(phase) * (1f - t) * 0.4f;
            }
            AudioClip clip = AudioClip.Create(name, samples, 1, sr, false);
            clip.SetData(data, 0);
            return clip;
        }
    }
}
