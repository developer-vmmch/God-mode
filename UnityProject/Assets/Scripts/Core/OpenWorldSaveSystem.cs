// OpenWorldSaveSystem.cs — POWER UNKNOWN V0.7I
// CSVS IT Tech — JSON Save & Load Foundation for Character States, Positions, Officer Mode & Tutorial.

using System;
using System.IO;
using UnityEngine;
using CSVS.GodMode.Characters;
using CSVS.GodMode.Navigation;
using CSVS.GodMode.Vehicles;

namespace CSVS.GodMode.Core
{
    [Serializable]
    public class KaraikaduSaveData
    {
        public int saveSchemaVersion = 2;
        public int activeCharacterIndex;
        public int officerModeIndex;
        public int tutorialStep;
        public float officerHp;
        public float officerEn;
        public float rajHp;
        public float waterHp;
        public float[] officerPos = new float[3];
        public float[] rajPos = new float[3];
        public float[] waterPos = new float[3];
        public float[] vmmPos = new float[3];
        public bool hasCustomWaypoint;
        public float waypointX;
        public float waypointZ;
        public int mapThemeIndex;
        public bool rotateMinimap = true;
    }

    public static class OpenWorldSaveSystem
    {
        public static string DefaultSavePath => Path.Combine(Application.persistentDataPath, "karaikadu_save.json");

        public static bool SaveGame(string path = null)
        {
            string targetPath = string.IsNullOrEmpty(path) ? DefaultSavePath : path;
            var mgr = CharacterSwitchManager.Instance;
            if (mgr == null) return false;

            var data = new KaraikaduSaveData
            {
                activeCharacterIndex = (int)mgr.ActiveCharacterID,
                officerModeIndex = (int)(mgr.GetRuntimeState(PlayableCharacterID.OfficerLourduraj)?.CurrentOfficerMode ?? OfficerGameplayMode.NormalOfficer),
                officerHp = mgr.GetRuntimeState(PlayableCharacterID.OfficerLourduraj)?.CurrentHealth ?? 150f,
                officerEn = mgr.GetRuntimeState(PlayableCharacterID.OfficerLourduraj)?.CurrentEnergy ?? 100f,
                rajHp = mgr.GetRuntimeState(PlayableCharacterID.StrengthHeroRaj)?.CurrentHealth ?? 300f,
                waterHp = mgr.GetRuntimeState(PlayableCharacterID.WaterGirl)?.CurrentHealth ?? 125f
            };

            var tut = UnityEngine.Object.FindFirstObjectByType<KaraikaduTutorialManager>();
            if (tut != null) data.tutorialStep = tut.CurrentStepIndex;

            foreach (var pc in UnityEngine.Object.FindObjectsByType<CentralizedPlayerController>(FindObjectsSortMode.None))
            {
                float[] arr = { pc.transform.position.x, pc.transform.position.y, pc.transform.position.z };
                if (pc.CharacterID == PlayableCharacterID.OfficerLourduraj) data.officerPos = arr;
                else if (pc.CharacterID == PlayableCharacterID.StrengthHeroRaj) data.rajPos = arr;
                else if (pc.CharacterID == PlayableCharacterID.WaterGirl) data.waterPos = arr;
            }

            var vmm = UnityEngine.Object.FindFirstObjectByType<VMM112VehicleController>();
            if (vmm != null)
                data.vmmPos = new[] { vmm.transform.position.x, vmm.transform.position.y, vmm.transform.position.z };

            var nav = WorldNavigationService.Instance != null
                ? WorldNavigationService.Instance
                : UnityEngine.Object.FindFirstObjectByType<WorldNavigationService>();
            if (nav != null && nav.HasActiveRoute)
            {
                data.hasCustomWaypoint = true;
                data.waypointX = nav.ActiveWaypoint.x;
                data.waypointZ = nav.ActiveWaypoint.z;
            }

            var mapUi = UnityEngine.Object.FindFirstObjectByType<CSVS.GodMode.UI.KaraikaduWorldMapUI>();
            if (mapUi != null)
            {
                data.mapThemeIndex = (int)mapUi.CurrentTheme;
                data.rotateMinimap = mapUi.RotateMinimapWithHeading;
            }

            File.WriteAllText(targetPath, JsonUtility.ToJson(data, true));
            return true;
        }

        public static bool LoadGame(string path = null)
        {
            string targetPath = string.IsNullOrEmpty(path) ? DefaultSavePath : path;
            if (!File.Exists(targetPath)) return false;

            KaraikaduSaveData data = JsonUtility.FromJson<KaraikaduSaveData>(File.ReadAllText(targetPath));
            if (data == null || CharacterSwitchManager.Instance == null) return false;

            // Schema v0/v1 -> v2 migration & invalid geographic coordinate sanitization
            if (data.saveSchemaVersion < 2)
            {
                data.saveSchemaVersion = 2;
                data.rotateMinimap = true;
            }
            SanitizePosArray(data.officerPos);
            SanitizePosArray(data.rajPos);
            SanitizePosArray(data.waterPos);
            SanitizePosArray(data.vmmPos);

            var mgr = CharacterSwitchManager.Instance;
            if (mgr.GetRuntimeState(PlayableCharacterID.OfficerLourduraj) is CharacterRuntimeState ost)
            {
                ost.CurrentHealth = data.officerHp;
                ost.CurrentEnergy = data.officerEn;
                ost.CurrentOfficerMode = (OfficerGameplayMode)data.officerModeIndex;
            }
            if (mgr.GetRuntimeState(PlayableCharacterID.StrengthHeroRaj) is CharacterRuntimeState rst)
                rst.CurrentHealth = data.rajHp;
            if (mgr.GetRuntimeState(PlayableCharacterID.WaterGirl) is CharacterRuntimeState wst)
                wst.CurrentHealth = data.waterHp;

            foreach (var pc in UnityEngine.Object.FindObjectsByType<CentralizedPlayerController>(FindObjectsSortMode.None))
            {
                float[] arr = pc.CharacterID == PlayableCharacterID.OfficerLourduraj ? data.officerPos :
                              pc.CharacterID == PlayableCharacterID.StrengthHeroRaj ? data.rajPos : data.waterPos;
                if (arr != null && arr.Length == 3)
                {
                    var cc = pc.GetComponent<CharacterController>();
                    if (cc != null) cc.enabled = false;
                    pc.transform.position = new Vector3(arr[0], arr[1], arr[2]);
                    if (cc != null) cc.enabled = true;
                }
            }

            var tut = UnityEngine.Object.FindFirstObjectByType<KaraikaduTutorialManager>();
            if (tut != null) tut.ForceSetStep(data.tutorialStep);
            mgr.SwitchImmediate((PlayableCharacterID)data.activeCharacterIndex);

            var nav = WorldNavigationService.Instance != null
                ? WorldNavigationService.Instance
                : UnityEngine.Object.FindFirstObjectByType<WorldNavigationService>();
            if (nav != null)
            {
                if (data.hasCustomWaypoint)
                {
                    nav.SetWaypoint(new Vector3(data.waypointX, 0f, data.waypointZ), isCustom: true, label: "Saved Waypoint");
                }
                else
                {
                    nav.ClearWaypoint();
                }
            }
            var mapUi = UnityEngine.Object.FindFirstObjectByType<CSVS.GodMode.UI.KaraikaduWorldMapUI>();
            if (mapUi != null)
            {
                mapUi.SetTheme((CSVS.GodMode.UI.WorldMapTheme)Mathf.Clamp(data.mapThemeIndex, 0, 2));
                mapUi.RotateMinimapWithHeading = data.rotateMinimap;
            }
            return true;
        }

        private static void SanitizePosArray(float[] arr)
        {
            if (arr == null || arr.Length < 3) return;
            for (int i = 0; i < 3; i++)
            {
                if (float.IsNaN(arr[i]) || float.IsInfinity(arr[i])) arr[i] = 0f;
            }
            // Recover out-of-developed-bounds or deep-ocean positions to safe Karaikadu Central road spawn
            if (arr[0] < -240f || arr[0] > 240f || arr[2] < -240f || arr[2] > 240f || arr[1] < -2f)
            {
                arr[0] = 0f;
                arr[1] = 0f;
                arr[2] = -1.5f;
            }
        }
    }
}
