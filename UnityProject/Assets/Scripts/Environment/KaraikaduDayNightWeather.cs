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

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;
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

            sunLight.intensity = Mathf.Lerp(0.45f, 1.35f, dayFactor) * weatherMult;
            RenderSettings.ambientIntensity = Mathf.Lerp(0.55f, 1.05f, dayFactor);
        }
    }
}
