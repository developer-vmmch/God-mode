# GIS PROJECTION VERIFICATION (PHASE 07.2B)

- **CRS:** WGS84 Ellipsoid (`a = 6378137.0m`, `1/f = 298.257223563`) -> **UTM Zone 44N (EPSG:32644)** (`lon0 = 81°E`, `k0 = 0.9996`, False Easting `500000m`).
- **Implementation:** `Tools/GIS/project_geographic_coordinates.py` (`wgs84_to_utm44n`, `utm44n_to_wgs84`, `latlon_to_unity_xz`).
- **Karaikal Origin -> Unity `(0, 0)`:** `(10.9254° N, 79.8380° E)` at `1 Unity unit = 1 metre`.
- **Measured Round-Trip Projection Error:** **`0.000134 m`** (`0.134 mm`) across bounding-box corners and origin, verified in Python and `Phase072ComprehensiveTests.T01_RealOsmDataset_HasProjectedUtm44NGraphAndFootprints`.
