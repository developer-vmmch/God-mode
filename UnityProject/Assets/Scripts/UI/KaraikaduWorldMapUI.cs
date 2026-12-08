using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using CSVS.GodMode.Core;
using CSVS.GodMode.Characters;
using CSVS.GodMode.Navigation;

namespace CSVS.GodMode.UI
{
    public enum WorldMapTheme
    {
        CoastalTerrain,
        MidnightTactical,
        ClassicOpenWorld
    }

    public enum MapMarkerFilter
    {
        All,
        Landmarks,
        HeroesAndVehicles,
        MissionsAndServices
    }

    /// <summary>
    /// Full-screen 3-theme Karaikadu 2040 World Map (Coastal Terrain default, Midnight Tactical,
    /// Classic Open World) + live circular bottom-left minimap with turn-by-turn GPS card.
    /// </summary>
    public class KaraikaduWorldMapUI : MonoBehaviour
    {
        public static KaraikaduWorldMapUI Instance { get; private set; }

        [Header("Dependencies")]
        [SerializeField] private KaraikaduMapData mapData;
        [SerializeField] private WorldNavigationService navigationService;

        [Header("Map State")]
        [SerializeField] private WorldMapTheme currentTheme = WorldMapTheme.CoastalTerrain;
        [SerializeField] private MapMarkerFilter activeFilter = MapMarkerFilter.All;
        [SerializeField] private bool rotateMinimapWithHeading = true;
        [SerializeField] private bool showMinimap = true;

        private bool _isFullMapOpen;
        private InputContext _previousContext = InputContext.Gameplay;
        private float _zoomLevel = 1.0f;
        private Vector2 _panOffset = Vector2.zero; // normalized [-0.5, 0.5]
        private string _searchQuery = string.Empty;
        private bool _isMiddleDragging;
        private Vector2 _lastMousePos;

        private readonly Dictionary<WorldMapTheme, Texture2D> _mapTextures = new Dictionary<WorldMapTheme, Texture2D>();
        private Texture2D _circleMaskTex;
        private Texture2D _radarClipTex;
        private Vector3 _lastRadarSamplePos = new Vector3(99999f, 0f, 99999f);
        private WorldMapTheme _lastRadarTheme = (WorldMapTheme)(-1);
        private float _lastRadarZoom = -1f;
        private Texture2D _whiteTex;
        private GUIStyle _labelStyle;
        private GUIStyle _boldStyle;
        private GUIStyle _titleStyle;

        public bool IsFullMapOpen => _isFullMapOpen;
        public WorldMapTheme CurrentTheme => currentTheme;
        public MapMarkerFilter ActiveFilter => activeFilter;
        public float ZoomLevel => _zoomLevel;
        public Vector2 PanOffset => _panOffset;
        public bool RotateMinimapWithHeading
        {
            get => rotateMinimapWithHeading;
            set => rotateMinimapWithHeading = value;
        }
        public string SearchQuery
        {
            get => _searchQuery;
            set => _searchQuery = value ?? string.Empty;
        }

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;
            EnsureDependencies();
        }

        private void OnDestroy()
        {
            foreach (var kv in _mapTextures)
            {
                if (kv.Value != null) Destroy(kv.Value);
            }
            _mapTextures.Clear();
            if (_circleMaskTex != null) Destroy(_circleMaskTex);
            if (_radarClipTex != null) Destroy(_radarClipTex);
            if (_whiteTex != null) Destroy(_whiteTex);
        }

        private void EnsureDependencies()
        {
            if (mapData == null)
            {
                mapData = KaraikaduMapData.Instance != null
                    ? KaraikaduMapData.Instance
                    : FindFirstObjectByType<KaraikaduMapData>();
                if (mapData == null) mapData = gameObject.AddComponent<KaraikaduMapData>();
            }
            if (navigationService == null)
            {
                navigationService = WorldNavigationService.Instance != null
                    ? WorldNavigationService.Instance
                    : FindFirstObjectByType<WorldNavigationService>();
                if (navigationService == null) navigationService = gameObject.AddComponent<WorldNavigationService>();
            }
        }

        public void OpenFullMap()
        {
            if (_isFullMapOpen) return;
            _previousContext = GameInputManager.CurrentContext == InputContext.Menu
                ? InputContext.Gameplay
                : GameInputManager.CurrentContext;
            GameInputManager.CurrentContext = InputContext.Menu;
            _isFullMapOpen = true;
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }

        public void CloseFullMap()
        {
            if (!_isFullMapOpen) return;
            _isFullMapOpen = false;
            _isMiddleDragging = false;
            GameInputManager.CurrentContext = _previousContext;
        }

        public void ToggleFullMap()
        {
            if (_isFullMapOpen) CloseFullMap();
            else OpenFullMap();
        }

        public void SetTheme(WorldMapTheme theme)
        {
            currentTheme = theme;
        }

        public void SetFilter(MapMarkerFilter filter)
        {
            activeFilter = filter;
        }

        public void CycleFilter()
        {
            int next = ((int)activeFilter + 1) % 4;
            activeFilter = (MapMarkerFilter)next;
        }

        public void ZoomBy(float delta)
        {
            _zoomLevel = Mathf.Clamp(_zoomLevel + delta, 0.6f, 6.0f);
        }

        public void ZoomAtNormalizedPoint(float delta, Vector2 normFocus)
        {
            float oldZoom = _zoomLevel;
            float newZoom = Mathf.Clamp(oldZoom + delta, 0.6f, 6.0f);
            if (Mathf.Approximately(oldZoom, newZoom)) return;
            Vector2 deltaOffset = (normFocus - new Vector2(0.5f, 0.5f)) * (1f / oldZoom - 1f / newZoom);
            _zoomLevel = newZoom;
            PanBy(deltaOffset);
        }

        public void PanBy(Vector2 delta)
        {
            _panOffset.x = Mathf.Clamp(_panOffset.x + delta.x, -0.55f, 0.55f);
            _panOffset.y = Mathf.Clamp(_panOffset.y + delta.y, -0.55f, 0.55f);
        }

        public void Recenter()
        {
            _zoomLevel = 1.0f;
            _panOffset = Vector2.zero;
        }

        public List<KaraikaduLandmark> FindMatchingLandmarks(string query)
        {
            EnsureDependencies();
            var results = new List<KaraikaduLandmark>();
            if (mapData?.Dataset?.landmarks == null) return results;
            foreach (var lm in mapData.Dataset.landmarks)
            {
                if (lm == null) continue;
                if (string.IsNullOrWhiteSpace(query) ||
                    lm.name.IndexOf(query, StringComparison.OrdinalIgnoreCase) >= 0 ||
                    lm.category.IndexOf(query, StringComparison.OrdinalIgnoreCase) >= 0)
                {
                    results.Add(lm);
                }
            }
            return results;
        }

        private void Update()
        {
            var kb = Keyboard.current;
            var mouse = Mouse.current;

            if (kb != null)
            {
                if (kb.mKey.wasPressedThisFrame)
                {
                    ToggleFullMap();
                    return;
                }

                if (_isFullMapOpen)
                {
                    if (kb.escapeKey.wasPressedThisFrame)
                    {
                        CloseFullMap();
                        return;
                    }
                    if (kb.homeKey.wasPressedThisFrame) Recenter();
                    if (kb.tabKey.wasPressedThisFrame) CycleFilter();

                    float panSpeed = 0.45f * Time.unscaledDeltaTime / Mathf.Max(0.6f, _zoomLevel);
                    Vector2 kbPan = Vector2.zero;
                    if (kb.wKey.isPressed || kb.upArrowKey.isPressed) kbPan.y += panSpeed;
                    if (kb.sKey.isPressed || kb.downArrowKey.isPressed) kbPan.y -= panSpeed;
                    if (kb.dKey.isPressed || kb.rightArrowKey.isPressed) kbPan.x += panSpeed;
                    if (kb.aKey.isPressed || kb.leftArrowKey.isPressed) kbPan.x -= panSpeed;
                    if (kbPan.sqrMagnitude > 0f) PanBy(kbPan);
                }
                else if (kb.nKey.wasPressedThisFrame)
                {
                    rotateMinimapWithHeading = !rotateMinimapWithHeading;
                }
            }

            if (_isFullMapOpen && mouse != null)
            {
                float scroll = mouse.scroll.ReadValue().y;
                if (Mathf.Abs(scroll) > 0.01f)
                {
                    ZoomBy(Mathf.Sign(scroll) * 0.18f);
                }

                Vector2 mp = mouse.position.ReadValue();
                if (mouse.middleButton.wasPressedThisFrame)
                {
                    _isMiddleDragging = true;
                    _lastMousePos = mp;
                }
                else if (mouse.middleButton.wasReleasedThisFrame)
                {
                    _isMiddleDragging = false;
                }
                else if (_isMiddleDragging && mouse.middleButton.isPressed)
                {
                    Vector2 d = mp - _lastMousePos;
                    _lastMousePos = mp;
                    PanBy(new Vector2(-d.x / Mathf.Max(400f, Screen.width), -d.y / Mathf.Max(400f, Screen.height)) / _zoomLevel);
                }
            }
        }

        private void OnGUI()
        {
            if (Event.current == null) return;
            EnsureDependencies();
            EnsureStyles();

            if (_isFullMapOpen)
            {
                DrawFullScreenMap();
            }
            else if (showMinimap)
            {
                DrawCircularMinimap();
            }
        }

        private void EnsureStyles()
        {
            if (_whiteTex == null)
            {
                _whiteTex = new Texture2D(1, 1, TextureFormat.RGBA32, false);
                _whiteTex.SetPixel(0, 0, Color.white);
                _whiteTex.Apply();
            }

            if (_labelStyle == null)
            {
                _labelStyle = new GUIStyle(GUI.skin.label)
                {
                    fontSize = 12,
                    normal = { textColor = Color.white }
                };
            }
            if (_boldStyle == null)
            {
                _boldStyle = new GUIStyle(GUI.skin.label)
                {
                    fontSize = 13,
                    fontStyle = FontStyle.Bold,
                    normal = { textColor = Color.white }
                };
            }
            if (_titleStyle == null)
            {
                _titleStyle = new GUIStyle(GUI.skin.label)
                {
                    fontSize = 18,
                    fontStyle = FontStyle.Bold,
                    normal = { textColor = new Color(0.95f, 0.97f, 1f) }
                };
            }
        }

        private Texture2D GetOrBuildThemeTexture(WorldMapTheme theme)
        {
            if (_mapTextures.TryGetValue(theme, out var existing) && existing != null)
            {
                return existing;
            }

            const int size = 512;
            var tex = new Texture2D(size, size, TextureFormat.RGBA32, false)
            {
                filterMode = FilterMode.Bilinear,
                wrapMode = TextureWrapMode.Clamp
            };

            Color landBase, landGreen, oceanColor, riverColor, gridColor;
            switch (theme)
            {
                case WorldMapTheme.MidnightTactical:
                    landBase = new Color(0.14f, 0.17f, 0.20f, 1f);
                    landGreen = new Color(0.16f, 0.22f, 0.20f, 1f);
                    oceanColor = new Color(0.06f, 0.13f, 0.21f, 1f);
                    riverColor = new Color(0.07f, 0.27f, 0.42f, 1f);
                    gridColor = new Color(0.24f, 0.30f, 0.36f, 0.45f);
                    break;
                case WorldMapTheme.ClassicOpenWorld:
                    landBase = new Color(0.64f, 0.63f, 0.56f, 1f);
                    landGreen = new Color(0.51f, 0.58f, 0.45f, 1f);
                    oceanColor = new Color(0.42f, 0.56f, 0.65f, 1f);
                    riverColor = new Color(0.27f, 0.49f, 0.66f, 1f);
                    gridColor = new Color(0.76f, 0.75f, 0.69f, 0.45f);
                    break;
                default: // CoastalTerrain (Default)
                    landBase = new Color(0.75f, 0.72f, 0.58f, 1f);
                    landGreen = new Color(0.43f, 0.59f, 0.39f, 1f);
                    oceanColor = new Color(0.15f, 0.46f, 0.64f, 1f);
                    riverColor = new Color(0.16f, 0.53f, 0.74f, 1f);
                    gridColor = new Color(0.84f, 0.80f, 0.68f, 0.35f);
                    break;
            }

            float half = mapData.PlayableHalfSizeMetres;
            for (int py = 0; py < size; py++)
            {
                float v = py / (float)(size - 1);
                float wz = (v * 2f - 1f) * half;

                // Coastline aligned with 3D BayOfBengal_Ocean (X = +280m) & sandy beach (+245m..+280m)
                float coastX = 280f + 10f * Mathf.Sin(wz * 0.004f);

                for (int px = 0; px < size; px++)
                {
                    float u = px / (float)(size - 1);
                    float wx = (u * 2f - 1f) * half;
                    float localRiverZ = -220f + 12f * Mathf.Sin(wx * 0.0055f);

                    Color c;
                    if (wx >= coastX)
                    {
                        c = oceanColor;
                    }
                    else if (Mathf.Abs(wz - localRiverZ) <= 20f)
                    {
                        c = riverColor;
                    }
                    else
                    {
                        float vegNoise = Mathf.PerlinNoise((wx + 1200f) * 0.0035f, (wz + 1200f) * 0.0035f);
                        c = Color.Lerp(landBase, landGreen, Mathf.SmoothStep(0.35f, 0.75f, vegNoise));
                        if (wx > coastX - 35f && theme == WorldMapTheme.CoastalTerrain)
                        {
                            c = Color.Lerp(c, new Color(0.88f, 0.82f, 0.64f, 1f), 0.85f);
                        }
                    }

                    tex.SetPixel(px, py, c);
                }
            }

            // Bake real OSM building footprints & road polylines onto the cached texture (so minimap shows real streets!)
            Color bldgTexCol = theme == WorldMapTheme.MidnightTactical
                ? new Color(0.24f, 0.30f, 0.36f, 1f)
                : new Color(0.50f, 0.47f, 0.40f, 1f);
            if (mapData.Dataset.buildings != null)
            {
                foreach (var b in mapData.Dataset.buildings)
                {
                    if (b == null) continue;
                    Vector2 nm = mapData.WorldToMap(new Vector3(b.x, 0f, b.z));
                    int cx = Mathf.RoundToInt(nm.x * (size - 1));
                    int cy = Mathf.RoundToInt(nm.y * (size - 1));
                    int rw = Mathf.Max(1, Mathf.RoundToInt((b.w / (2f * half)) * size * 0.5f));
                    int rd = Mathf.Max(1, Mathf.RoundToInt((b.d / (2f * half)) * size * 0.5f));
                    for (int dy = -rd; dy <= rd; dy++)
                        for (int dx = -rw; dx <= rw; dx++)
                            if (cx + dx >= 0 && cx + dx < size && cy + dy >= 0 && cy + dy < size)
                                tex.SetPixel(cx + dx, cy + dy, bldgTexCol);
                }
            }

            Color roadTexCol = theme == WorldMapTheme.MidnightTactical
                ? new Color(0.58f, 0.65f, 0.72f, 1f)
                : new Color(0.92f, 0.87f, 0.76f, 1f);
            if (mapData.Dataset.roadPolylines != null)
            {
                foreach (var poly in mapData.Dataset.roadPolylines)
                {
                    if (poly == null || poly.points == null || poly.points.Count < 2) continue;
                    int radius = (poly.roadClass == "trunk" || poly.roadClass == "primary") ? 1 : 0;
                    for (int i = 0; i < poly.points.Count - 1; i++)
                    {
                        Vector2 n1 = mapData.WorldToMap(poly.points[i].WorldPosition);
                        Vector2 n2 = mapData.WorldToMap(poly.points[i + 1].WorldPosition);
                        RasterizeLine(tex, size,
                            Mathf.RoundToInt(n1.x * (size - 1)), Mathf.RoundToInt(n1.y * (size - 1)),
                            Mathf.RoundToInt(n2.x * (size - 1)), Mathf.RoundToInt(n2.y * (size - 1)),
                            roadTexCol, radius);
                    }
                }
            }

            tex.Apply();
            _mapTextures[theme] = tex;
            return tex;
        }

        private static void RasterizeLine(Texture2D tex, int size, int x0, int y0, int x1, int y1, Color col, int radius)
        {
            int dx = Mathf.Abs(x1 - x0), sx = x0 < x1 ? 1 : -1;
            int dy = -Mathf.Abs(y1 - y0), sy = y0 < y1 ? 1 : -1;
            int err = dx + dy;
            int steps = 0;
            while (steps++ < 1024)
            {
                for (int oy = -radius; oy <= radius; oy++)
                    for (int ox = -radius; ox <= radius; ox++)
                        if (x0 + ox >= 0 && x0 + ox < size && y0 + oy >= 0 && y0 + oy < size)
                            tex.SetPixel(x0 + ox, y0 + oy, col);
                if (x0 == x1 && y0 == y1) break;
                int e2 = 2 * err;
                if (e2 >= dy) { err += dy; x0 += sx; }
                if (e2 <= dx) { err += dx; y0 += sy; }
            }
        }

        private Texture2D GetOrBuildCircleMaskTexture()
        {
            if (_circleMaskTex != null) return _circleMaskTex;
            const int s = 128;
            var tex = new Texture2D(s, s, TextureFormat.RGBA32, false);
            float r = s * 0.5f;
            for (int y = 0; y < s; y++)
            {
                for (int x = 0; x < s; x++)
                {
                    float dx = x + 0.5f - r;
                    float dy = y + 0.5f - r;
                    float d = Mathf.Sqrt(dx * dx + dy * dy);
                    if (d <= r - 3f)
                        tex.SetPixel(x, y, new Color(1f, 1f, 1f, 0.14f));
                    else if (d <= r)
                        tex.SetPixel(x, y, new Color(0.55f, 0.64f, 0.74f, 0.95f));
                    else
                        tex.SetPixel(x, y, Color.clear);
                }
            }
            tex.Apply();
            _circleMaskTex = tex;
            return tex;
        }

        private Vector2 WorldToMapRect(Vector3 worldPos, Rect mapRect)
        {
            Vector2 norm = mapData.WorldToMap(worldPos);
            Vector2 centered = (norm - new Vector2(0.5f, 0.5f) - _panOffset) * _zoomLevel + new Vector2(0.5f, 0.5f);
            float sx = mapRect.x + centered.x * mapRect.width;
            float sy = mapRect.y + (1f - centered.y) * mapRect.height;
            return new Vector2(sx, sy);
        }

        private Vector3 MapRectToWorld(Vector2 screenPos, Rect mapRect)
        {
            float nx = (screenPos.x - mapRect.x) / mapRect.width;
            float ny = 1f - ((screenPos.y - mapRect.y) / mapRect.height);
            Vector2 norm = (new Vector2(nx, ny) - new Vector2(0.5f, 0.5f)) / _zoomLevel + new Vector2(0.5f, 0.5f) + _panOffset;
            return mapData.MapToWorld(norm);
        }

        private void DrawFullScreenMap()
        {
            // Dark backdrop
            DrawSolidRect(new Rect(0, 0, Screen.width, Screen.height), new Color(0.05f, 0.08f, 0.12f, 0.96f));

            // Top bar
            Rect topBar = new Rect(16, 12, Screen.width - 32, 52);
            DrawSolidRect(topBar, new Color(0.09f, 0.13f, 0.19f, 0.95f));
            GUI.Label(new Rect(28, 22, 340, 30), "KARAIKADU 2040 — WORLD MAP", _titleStyle);

            // Theme pills
            DrawThemeButton(new Rect(380, 20, 130, 32), "Coastal Terrain", WorldMapTheme.CoastalTerrain);
            DrawThemeButton(new Rect(518, 20, 135, 32), "Midnight Tactical", WorldMapTheme.MidnightTactical);
            DrawThemeButton(new Rect(661, 20, 145, 32), "Classic Open World", WorldMapTheme.ClassicOpenWorld);

            // Filter + Search + Recenter + Close on right
            if (GUI.Button(new Rect(Screen.width - 430, 20, 145, 32), $"Filter: {activeFilter}"))
            {
                CycleFilter();
            }
            _searchQuery = GUI.TextField(new Rect(Screen.width - 275, 20, 130, 32), _searchQuery);
            if (GUI.Button(new Rect(Screen.width - 138, 20, 62, 32), "Home")) Recenter();
            if (GUI.Button(new Rect(Screen.width - 70, 20, 44, 32), "X")) CloseFullMap();

            // Main Map Viewport
            Rect mapRect = new Rect(20, 72, Screen.width - 40, Screen.height - 122);
            GUI.BeginGroup(mapRect);
            Rect localRect = new Rect(0, 0, mapRect.width, mapRect.height);

            Texture2D tex = GetOrBuildThemeTexture(currentTheme);
            // Draw zoomed/panned UV rect
            float uvW = 1f / _zoomLevel;
            float uvH = 1f / _zoomLevel;
            Rect uvRect = new Rect(0.5f + _panOffset.x - uvW * 0.5f, 0.5f + _panOffset.y - uvH * 0.5f, uvW, uvH);
            GUI.DrawTextureWithTexCoords(localRect, tex, uvRect, false);

            // Building Footprints from real Karaikal OSM
            if (mapData.Dataset.buildings != null)
            {
                Color bldgCol = currentTheme == WorldMapTheme.MidnightTactical
                    ? new Color(0.24f, 0.30f, 0.36f, 0.65f)
                    : new Color(0.45f, 0.42f, 0.36f, 0.55f);
                foreach (var b in mapData.Dataset.buildings)
                {
                    if (b == null) continue;
                    Vector2 bp = WorldToMapRect(new Vector3(b.x, 0f, b.z), localRect);
                    float bw = Mathf.Max(2f, (b.w / (2f * mapData.PlayableHalfSizeMetres)) * localRect.width * _zoomLevel);
                    float bd = Mathf.Max(2f, (b.d / (2f * mapData.PlayableHalfSizeMetres)) * localRect.height * _zoomLevel);
                    DrawSolidRect(new Rect(bp.x - bw * 0.5f, bp.y - bd * 0.5f, bw, bd), bldgCol);
                }
            }

            // Roads from real Karaikal OSM roadPolylines (fallback to edges)
            Color roadCol = currentTheme == WorldMapTheme.MidnightTactical
                ? new Color(0.55f, 0.62f, 0.68f, 0.85f)
                : new Color(0.92f, 0.87f, 0.76f, 0.9f);

            if (mapData.Dataset.roadPolylines != null && mapData.Dataset.roadPolylines.Count > 0)
            {
                foreach (var poly in mapData.Dataset.roadPolylines)
                {
                    if (poly == null || poly.points == null || poly.points.Count < 2) continue;
                    float w = poly.roadClass == "trunk" || poly.roadClass == "primary" ? 3.8f :
                              poly.roadClass == "secondary" || poly.roadClass == "tertiary" ? 2.6f : 1.5f;
                    for (int i = 0; i < poly.points.Count - 1; i++)
                    {
                        Vector2 p1 = WorldToMapRect(poly.points[i].WorldPosition, localRect);
                        Vector2 p2 = WorldToMapRect(poly.points[i + 1].WorldPosition, localRect);
                        DrawLine(p1, p2, roadCol, w);
                    }
                }
            }
            else
            {
                foreach (var edge in mapData.Dataset.edges)
                {
                    var n1 = mapData.GetNode(edge.from);
                    var n2 = mapData.GetNode(edge.to);
                    if (n1 == null || n2 == null) continue;
                    Vector2 p1 = WorldToMapRect(n1.WorldPosition, localRect);
                    Vector2 p2 = WorldToMapRect(n2.WorldPosition, localRect);
                    DrawLine(p1, p2, roadCol, 3.5f);
                }
            }

            // Purple GPS Route
            if (navigationService != null && navigationService.HasActiveRoute && navigationService.RoutePoints.Count >= 2)
            {
                Color gpsPurple = new Color(0.71f, 0.30f, 0.98f, 1f);
                for (int i = 0; i < navigationService.RoutePoints.Count - 1; i++)
                {
                    Vector2 p1 = WorldToMapRect(navigationService.RoutePoints[i], localRect);
                    Vector2 p2 = WorldToMapRect(navigationService.RoutePoints[i + 1], localRect);
                    DrawLine(p1, p2, Color.black, 6.5f);
                    DrawLine(p1, p2, gpsPurple, 4.2f);
                }
            }

            // Landmarks & Filter (zoom-dependent labels for OSM POIs; implemented vs planned distinction)
            foreach (var lm in FindMatchingLandmarks(_searchQuery))
            {
                if (!PassesFilter(lm.category)) continue;
                if (!lm.implemented && _zoomLevel < 1.1f && !string.Equals(lm.category, "District", StringComparison.OrdinalIgnoreCase)) continue;
                Vector2 p = WorldToMapRect(lm.WorldPosition, localRect);
                Color badge = lm.implemented ? GetCategoryColor(lm.category) : new Color(0.55f, 0.58f, 0.62f, 0.85f);
                DrawSolidRect(new Rect(p.x - 6, p.y - 6, 12, 12), Color.black);
                DrawSolidRect(new Rect(p.x - 4, p.y - 4, 8, 8), badge);
                string lbl = lm.implemented ? lm.name : $"{lm.name} (Planned)";
                GUI.Label(new Rect(p.x + 8, p.y - 8, 190, 20), lbl, _labelStyle);
            }

            // Custom Waypoint Ring
            if (navigationService != null && navigationService.HasActiveRoute)
            {
                Vector2 wp = WorldToMapRect(navigationService.ActiveWaypoint, localRect);
                DrawSolidRect(new Rect(wp.x - 8, wp.y - 8, 16, 16), new Color(0.75f, 0.35f, 1f, 0.9f));
                DrawSolidRect(new Rect(wp.x - 4, wp.y - 4, 8, 8), Color.white);
            }

            // Player Marker
            Vector3 playerPos = ResolvePlayerPosition();
            Vector2 pp = WorldToMapRect(playerPos, localRect);
            DrawSolidRect(new Rect(pp.x - 7, pp.y - 7, 14, 14), new Color(0.13f, 0.83f, 0.93f, 1f));

            // Geographic Water Labels + North Indicator
            GUI.Label(new Rect(mapRect.width - 140, mapRect.height * 0.45f, 130, 24), "BAY OF BENGAL", _boldStyle);
            GUI.Label(new Rect(mapRect.width * 0.16f, mapRect.height * 0.60f, 140, 24), "Arasalar River", _boldStyle);
            GUI.Label(new Rect(mapRect.width - 36, 14, 24, 24), "N", _titleStyle);

            // Handle Map Clicks (LMB = Set Waypoint, RMB = Clear Waypoint)
            Event e = Event.current;
            if (e != null && e.type == EventType.MouseDown && localRect.Contains(e.mousePosition))
            {
                if (e.button == 0)
                {
                    Vector3 worldTarget = MapRectToWorld(e.mousePosition, localRect);
                    navigationService?.SetWaypoint(worldTarget, isCustom: true, label: "Custom Waypoint");
                    e.Use();
                }
                else if (e.button == 1)
                {
                    navigationService?.ClearWaypoint();
                    e.Use();
                }
            }

            GUI.EndGroup();

            // Legend Box (bottom-left inside map)
            Rect legendRect = new Rect(32, Screen.height - 155, 220, 92);
            DrawSolidRect(legendRect, new Color(0.06f, 0.09f, 0.14f, 0.88f));
            GUI.Label(new Rect(legendRect.x + 10, legendRect.y + 8, 200, 20), "Cyan: Player Location", _labelStyle);
            GUI.Label(new Rect(legendRect.x + 10, legendRect.y + 28, 200, 20), "Purple: GPS Route / Waypoint", _labelStyle);
            GUI.Label(new Rect(legendRect.x + 10, legendRect.y + 48, 200, 20), "Blue: Police HQ | Gold: Districts", _labelStyle);
            GUI.Label(new Rect(legendRect.x + 10, legendRect.y + 68, 200, 20), $"Zoom: {_zoomLevel:F1}x", _labelStyle);

            // Bottom Hint Bar
            GUI.Label(new Rect(22, Screen.height - 38, Screen.width - 44, 24),
                "LMB: Set Waypoint  |  RMB: Clear Waypoint  |  Wheel: Zoom  |  Middle-Drag / WASD: Pan  |  Tab: Filter  |  Home: Recenter  |  M / Esc: Close",
                _labelStyle);
        }

        private void DrawThemeButton(Rect r, string label, WorldMapTheme theme)
        {
            Color prev = GUI.backgroundColor;
            GUI.backgroundColor = currentTheme == theme ? new Color(0.20f, 0.65f, 0.90f) : new Color(0.22f, 0.26f, 0.32f);
            if (GUI.Button(r, label)) SetTheme(theme);
            GUI.backgroundColor = prev;
        }

        private void DrawCircularMinimap()
        {
            const float radarSize = 148f;
            float margin = 20f;
            float radarX = margin;
            // Positioned cleanly above Phase05GameplayHUD bottom-left ControlsPanel (y=20..50 from bottom)
            float radarY = Screen.height - radarSize - 64f;
            Rect radarRect = new Rect(radarX, radarY, radarSize, radarSize);

            Vector3 playerPos = ResolvePlayerPosition();
            float modeZoom = navigationService != null && navigationService.ActiveProfile == NavigationProfile.Driving ? 4.2f : 5.5f;

            // Genuinely clipped circular radar texture (zero square corners, real OSM roads/water/buildings)
            Texture2D radarTex = GetOrUpdateCircularRadarTexture(playerPos, modeZoom);
            GUI.DrawTexture(radarRect, radarTex, ScaleMode.StretchToFill, true);

            // Player center chevron
            Vector2 center = new Vector2(radarX + radarSize * 0.5f, radarY + radarSize * 0.5f);
            DrawSolidRect(new Rect(center.x - 5, center.y - 5, 10, 10), new Color(0.13f, 0.83f, 0.93f, 1f));

            // North indicator badge at top of radar
            DrawSolidRect(new Rect(center.x - 11, radarY - 10, 22, 20), new Color(0.08f, 0.11f, 0.16f, 0.95f));
            GUI.Label(new Rect(center.x - 5, radarY - 9, 18, 20), "N", _boldStyle);

            // Turn-by-Turn GPS Card to the right of the circular minimap
            if (navigationService != null && navigationService.HasActiveRoute)
            {
                Rect gpsCard = new Rect(radarX + radarSize + 16, radarY + 28, 220, 88);
                DrawSolidRect(gpsCard, new Color(0.07f, 0.11f, 0.16f, 0.92f));
                GUI.Label(new Rect(gpsCard.x + 12, gpsCard.y + 8, 196, 20), "GPS NAVIGATION", _boldStyle);
                GUI.Label(new Rect(gpsCard.x + 12, gpsCard.y + 30, 196, 22), navigationService.CurrentInstruction, _titleStyle);
                GUI.Label(new Rect(gpsCard.x + 12, gpsCard.y + 58, 196, 20),
                    $"{navigationService.DestinationLabel} ({navigationService.DistanceRemaining:F0}m)", _labelStyle);
            }
        }

        private Texture2D GetOrUpdateCircularRadarTexture(Vector3 playerPos, float modeZoom)
        {
            const int s = 128;
            if (_radarClipTex == null)
            {
                _radarClipTex = new Texture2D(s, s, TextureFormat.RGBA32, false)
                {
                    filterMode = FilterMode.Bilinear,
                    wrapMode = TextureWrapMode.Clamp
                };
            }

            if (Vector3.Distance(playerPos, _lastRadarSamplePos) < 1.5f &&
                _lastRadarTheme == currentTheme &&
                Mathf.Approximately(_lastRadarZoom, modeZoom))
            {
                return _radarClipTex;
            }

            _lastRadarSamplePos = playerPos;
            _lastRadarTheme = currentTheme;
            _lastRadarZoom = modeZoom;

            Texture2D src = GetOrBuildThemeTexture(currentTheme);
            Vector2 norm = mapData.WorldToMap(playerPos);
            float uvW = 1f / modeZoom;
            float r = s * 0.5f;
            Color borderCol = new Color(0.55f, 0.64f, 0.74f, 0.96f);

            for (int y = 0; y < s; y++)
            {
                for (int x = 0; x < s; x++)
                {
                    float dx = x + 0.5f - r;
                    float dy = y + 0.5f - r;
                    float d = Mathf.Sqrt(dx * dx + dy * dy);
                    if (d > r)
                    {
                        _radarClipTex.SetPixel(x, y, Color.clear);
                    }
                    else if (d >= r - 2.5f)
                    {
                        _radarClipTex.SetPixel(x, y, borderCol);
                    }
                    else
                    {
                        float u = norm.x + ((x / (float)(s - 1)) - 0.5f) * uvW;
                        float v = norm.y + ((y / (float)(s - 1)) - 0.5f) * uvW;
                        Color c = (u >= 0f && u <= 1f && v >= 0f && v <= 1f)
                            ? src.GetPixelBilinear(u, v)
                            : new Color(0.06f, 0.13f, 0.21f, 1f);
                        _radarClipTex.SetPixel(x, y, c);
                    }
                }
            }
            _radarClipTex.Apply();
            return _radarClipTex;
        }

        private bool PassesFilter(string category)
        {
            if (activeFilter == MapMarkerFilter.All) return true;
            if (activeFilter == MapMarkerFilter.Landmarks)
                return category == "District" || category == "Beach" || category == "Port";
            if (activeFilter == MapMarkerFilter.HeroesAndVehicles)
                return category == "Garage" || category == "Hero" || category == "Mehazode";
            if (activeFilter == MapMarkerFilter.MissionsAndServices)
                return category == "PoliceHQ" || category == "Hospital" || category == "SafeHouse" || category == "Charging" || category == "Research" || category == "Shop";
            return true;
        }

        private static Color GetCategoryColor(string category)
        {
            switch (category)
            {
                case "PoliceHQ": return new Color(0.24f, 0.54f, 0.96f, 1f);
                case "Hospital": return new Color(0.94f, 0.28f, 0.28f, 1f);
                case "Beach":
                case "Port": return new Color(0.16f, 0.78f, 0.92f, 1f);
                case "Garage":
                case "Charging": return new Color(0.68f, 0.36f, 0.96f, 1f);
                default: return new Color(0.96f, 0.76f, 0.24f, 1f);
            }
        }

        private Vector3 ResolvePlayerPosition()
        {
            if (CharacterSwitchManager.Instance != null)
            {
                var activeId = CharacterSwitchManager.Instance.ActiveCharacterID;
                foreach (var pc in FindObjectsByType<CentralizedPlayerController>(FindObjectsSortMode.None))
                {
                    if (pc != null && pc.CharacterID == activeId) return pc.transform.position;
                }
            }
            var player = GameObject.FindWithTag("Player");
            return player != null ? player.transform.position : Vector3.zero;
        }

        private void DrawSolidRect(Rect r, Color c)
        {
            Color prev = GUI.color;
            GUI.color = c;
            GUI.DrawTexture(r, _whiteTex);
            GUI.color = prev;
        }

        private void DrawLine(Vector2 a, Vector2 b, Color c, float width)
        {
            Vector2 d = b - a;
            float len = d.magnitude;
            if (len < 0.5f) return;
            float angle = Mathf.Atan2(d.y, d.x) * Mathf.Rad2Deg;
            Matrix4x4 prevMat = GUI.matrix;
            Color prevCol = GUI.color;
            GUI.color = c;
            GUIUtility.RotateAroundPivot(angle, a);
            GUI.DrawTexture(new Rect(a.x, a.y - width * 0.5f, len, width), _whiteTex);
            GUI.matrix = prevMat;
            GUI.color = prevCol;
        }
    }
}
