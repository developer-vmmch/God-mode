using UnityEngine;
using UnityEngine.InputSystem;

namespace CSVS.GodMode.Environment
{
    public enum KaraikaduWeatherState
    {
        ClearCoastal,
        WarmBreeze,
        TropicalOvercast,
        CoastalShower
    }

    /// <summary>
    /// Smooth 24-hour tropical Karaikal day-night & weather cycle (Phase 08G).
    /// Keeps gameplay clearly readable at all times without hiding defects in heavy fog.
    /// </summary>
    public class KaraikaduDayNightWeather : MonoBehaviour
    {
        public static KaraikaduDayNightWeather Instance { get; private set; }

        [SerializeField, Range(0f, 24f)] private float timeOfDayHours = 10.5f;
        [SerializeField] private float cycleSpeedHoursPerSecond = 0.02f;
        [SerializeField] private KaraikaduWeatherState weather = KaraikaduWeatherState.ClearCoastal;
        [SerializeField] private Light sunLight;

        public float TimeOfDayHours => timeOfDayHours;
        public KaraikaduWeatherState Weather => weather;
        public bool IsRainingVisible => _rainParticles != null && _rainParticles.isPlaying;

        private ParticleSystem _rainParticles;
        private Material _asphaltMat;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;
            EnsureRainSystem();
        }

        private void EnsureRainSystem()
        {
            if (_rainParticles != null) return;
            var go = new GameObject("Karaikadu_RainParticles");
            go.transform.SetParent(transform);
            _rainParticles = go.AddComponent<ParticleSystem>();
            var main = _rainParticles.main;
            main.loop = true;
            main.startLifetime = 0.9f;
            main.startSpeed = 18f;
            main.startSize = 0.08f;
            main.maxParticles = 400;
            main.simulationSpace = ParticleSystemSimulationSpace.World;
            main.startColor = new Color(0.75f, 0.86f, 0.98f, 0.65f);
            var shape = _rainParticles.shape;
            shape.shapeType = ParticleSystemShapeType.Box;
            shape.scale = new Vector3(28f, 1f, 28f);
            var pr = _rainParticles.GetComponent<ParticleSystemRenderer>();
            if (pr != null)
            {
                var sh = Shader.Find("Universal Render Pipeline/Particles/Unlit") ?? Shader.Find("Universal Render Pipeline/Lit");
                if (sh != null)
                {
                    var m = new Material(sh) { color = new Color(0.75f, 0.88f, 1f, 0.7f) };
                    pr.sharedMaterial = m;
                }
            }
            _rainParticles.Stop();
        }

        private void Update()
        {
            timeOfDayHours = (timeOfDayHours + Time.deltaTime * cycleSpeedHoursPerSecond) % 24f;
            var kb = Keyboard.current;
            if (kb != null && kb.f11Key.wasPressedThisFrame)
            {
                CycleWeather();
            }
            ApplyLighting();
        }

        public void SetTimeOfDay(float hours)
        {
            timeOfDayHours = Mathf.Repeat(hours, 24f);
            ApplyLighting();
        }

        public void SetWeather(KaraikaduWeatherState newWeather)
        {
            weather = newWeather;
            ApplyLighting();
        }

        public void CycleWeather()
        {
            weather = (KaraikaduWeatherState)(((int)weather + 1) % 4);
            ApplyLighting();
        }

        private void ApplyLighting()
        {
            if (sunLight == null)
            {
                foreach (var l in FindObjectsByType<Light>(FindObjectsSortMode.None))
                {
                    if (l.type == LightType.Directional) { sunLight = l; break; }
                }
            }
            if (sunLight == null) return;

            float sunAngle = (timeOfDayHours / 24f) * 360f - 90f;
            sunLight.transform.rotation = Quaternion.Euler(Mathf.Clamp(sunAngle, 12f, 168f), 38f, 0f);

            float dayFactor = Mathf.Clamp01(Mathf.Sin((timeOfDayHours - 5f) / 14f * Mathf.PI));
            float weatherMult = weather == KaraikaduWeatherState.TropicalOvercast ? 0.78f :
                                weather == KaraikaduWeatherState.CoastalShower ? 0.70f : 1.0f;

            sunLight.intensity = Mathf.Lerp(0.14f, 1.35f, dayFactor) * weatherMult;
            RenderSettings.ambientMode = UnityEngine.Rendering.AmbientMode.Flat;
            RenderSettings.ambientLight = Color.Lerp(new Color(0.12f, 0.15f, 0.25f), new Color(0.55f, 0.58f, 0.62f), dayFactor);
            RenderSettings.ambientIntensity = Mathf.Lerp(0.35f, 1.05f, dayFactor);

            EnsureRainSystem();
            if (_rainParticles != null)
            {
                if (Camera.main != null)
                    _rainParticles.transform.position = Camera.main.transform.position + Vector3.up * 12f + Camera.main.transform.forward * 8f;

                if (weather == KaraikaduWeatherState.CoastalShower)
                {
                    if (!_rainParticles.isPlaying) _rainParticles.Play();
                }
                else
                {
                    if (_rainParticles.isPlaying) _rainParticles.Stop();
                }
            }
        }
    }
}
