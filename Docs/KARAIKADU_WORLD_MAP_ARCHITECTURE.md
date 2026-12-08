# KARAIKADU WORLD MAP ARCHITECTURE (PHASE 07.1E)

- **Component:** `UnityProject/Assets/Scripts/UI/KaraikaduWorldMapUI.cs`
- **Themes:** `CoastalTerrain` (default), `MidnightTactical`, and `ClassicOpenWorld`, each rendered via a cached `512×512` `Texture2D` generated from `KaraikaduMapData` coastline, Arasalar River, and urban grid bounds.
- **Overlays:** Vector road edges, purple GPS route polyline, category-colored landmarks, custom waypoint ring, cyan player marker, `BAY OF BENGAL` & `Arasalar River` labels, North indicator, and legend box.
- **Input Isolation:** `OpenFullMap()` sets `GameInputManager.CurrentContext = InputContext.Menu` so movement/shooting/combat never fire while interacting with the map.
