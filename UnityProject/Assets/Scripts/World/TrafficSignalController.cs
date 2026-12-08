// TrafficSignalController.cs — POWER UNKNOWN V0.7B
// CSVS IT Tech — Real-Time Intersection Traffic Signal Cycling (Red / Yellow / Green).

using UnityEngine;

namespace CSVS.GodMode.World
{
    public enum SignalAspect { Green, Yellow, Red }

    public class TrafficSignalController : MonoBehaviour
    {
        [SerializeField] private float greenDuration = 10f;
        [SerializeField] private float yellowDuration = 2.5f;

        public SignalAspect NorthSouthAspect { get; private set; } = SignalAspect.Green;
        public SignalAspect EastWestAspect { get; private set; } = SignalAspect.Red;
        public bool IsNorthSouthGreen => NorthSouthAspect == SignalAspect.Green;
        public bool IsEastWestGreen => EastWestAspect == SignalAspect.Green;

        private float _cycleTimer = 0f;

        private void Update()
        {
            float halfCycle = greenDuration + yellowDuration;
            _cycleTimer = (_cycleTimer + Time.deltaTime) % (halfCycle * 2f);

            if (_cycleTimer < greenDuration)
            {
                NorthSouthAspect = SignalAspect.Green;
                EastWestAspect = SignalAspect.Red;
            }
            else if (_cycleTimer < halfCycle)
            {
                NorthSouthAspect = SignalAspect.Yellow;
                EastWestAspect = SignalAspect.Red;
            }
            else if (_cycleTimer < halfCycle + greenDuration)
            {
                NorthSouthAspect = SignalAspect.Red;
                EastWestAspect = SignalAspect.Green;
            }
            else
            {
                NorthSouthAspect = SignalAspect.Red;
                EastWestAspect = SignalAspect.Yellow;
            }
        }

        public void SetCycleTimeForTest(float t)
        {
            _cycleTimer = t;
            float halfCycle = greenDuration + yellowDuration;
            float c = _cycleTimer % (halfCycle * 2f);
            NorthSouthAspect = c < greenDuration ? SignalAspect.Green : (c < halfCycle ? SignalAspect.Yellow : SignalAspect.Red);
            EastWestAspect = (c >= halfCycle && c < halfCycle + greenDuration) ? SignalAspect.Green : (c >= halfCycle + greenDuration ? SignalAspect.Yellow : SignalAspect.Red);
        }
    }
}
