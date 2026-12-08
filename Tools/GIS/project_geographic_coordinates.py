import math

# WGS84 Ellipsoid Constants
WGS84_A = 6378137.0
WGS84_F = 1.0 / 298.257223563
WGS84_E2 = 2.0 * WGS84_F - WGS84_F * WGS84_F
WGS84_EP2 = WGS84_E2 / (1.0 - WGS84_E2)

# UTM Zone 44N (Central Meridian = 81 deg E, covers 78E - 84E including Karaikal 79.838E)
UTM44_K0 = 0.9996
UTM44_LON0_RAD = math.radians(81.0)
UTM44_FALSE_EASTING = 500000.0
UTM44_FALSE_NORTHING = 0.0

# Karaikal Origin -> Unity (0, 0) at 1 Unity unit = 1 metre
ORIGIN_LAT = 10.9254
ORIGIN_LON = 79.8380

def wgs84_to_utm44n(lat_deg, lon_deg):
    lat = math.radians(lat_deg)
    lon = math.radians(lon_deg)
    sin_lat = math.sin(lat)
    cos_lat = math.cos(lat)
    tan_lat = math.tan(lat)

    n = WGS84_A / math.sqrt(1.0 - WGS84_E2 * sin_lat * sin_lat)
    t = tan_lat * tan_lat
    c = WGS84_EP2 * cos_lat * cos_lat
    a = cos_lat * (lon - UTM44_LON0_RAD)

    m = WGS84_A * (
        (1.0 - WGS84_E2 / 4.0 - 3.0 * WGS84_E2**2 / 64.0 - 5.0 * WGS84_E2**3 / 256.0) * lat
        - (3.0 * WGS84_E2 / 8.0 + 3.0 * WGS84_E2**2 / 32.0 + 45.0 * WGS84_E2**3 / 1024.0) * math.sin(2.0 * lat)
        + (15.0 * WGS84_E2**2 / 256.0 + 45.0 * WGS84_E2**3 / 1024.0) * math.sin(4.0 * lat)
        - (35.0 * WGS84_E2**3 / 3072.0) * math.sin(6.0 * lat)
    )

    easting = UTM44_FALSE_EASTING + UTM44_K0 * n * (
        a
        + (1.0 - t + c) * (a**3) / 6.0
        + (5.0 - 18.0 * t + t * t + 72.0 * c - 58.0 * WGS84_EP2) * (a**5) / 120.0
    )
    northing = UTM44_FALSE_NORTHING + UTM44_K0 * (
        m
        + n * tan_lat * (
            (a**2) / 2.0
            + (5.0 - t + 9.0 * c + 4.0 * c * c) * (a**4) / 24.0
            + (61.0 - 58.0 * t + t * t + 600.0 * c - 330.0 * WGS84_EP2) * (a**6) / 720.0
        )
    )
    return easting, northing

def utm44n_to_wgs84(easting, northing):
    x = easting - UTM44_FALSE_EASTING
    y = northing - UTM44_FALSE_NORTHING
    m = y / UTM44_K0
    mu = m / (WGS84_A * (1.0 - WGS84_E2 / 4.0 - 3.0 * WGS84_E2**2 / 64.0 - 5.0 * WGS84_E2**3 / 256.0))
    e1 = (1.0 - math.sqrt(1.0 - WGS84_E2)) / (1.0 + math.sqrt(1.0 - WGS84_E2))

    phi1 = (
        mu
        + (3.0 * e1 / 2.0 - 27.0 * (e1**3) / 32.0) * math.sin(2.0 * mu)
        + (21.0 * (e1**2) / 16.0 - 55.0 * (e1**4) / 32.0) * math.sin(4.0 * mu)
        + (151.0 * (e1**3) / 96.0) * math.sin(6.0 * mu)
    )

    sin_p = math.sin(phi1)
    cos_p = math.cos(phi1)
    tan_p = math.tan(phi1)
    n1 = WGS84_A / math.sqrt(1.0 - WGS84_E2 * sin_p * sin_p)
    t1 = tan_p * tan_p
    c1 = WGS84_EP2 * cos_p * cos_p
    r1 = WGS84_A * (1.0 - WGS84_E2) / ((1.0 - WGS84_E2 * sin_p * sin_p) ** 1.5)
    d = x / (n1 * UTM44_K0)

    lat = phi1 - (n1 * tan_p / r1) * (
        (d**2) / 2.0
        - (5.0 + 3.0 * t1 + 10.0 * c1 - 4.0 * c1 * c1 - 9.0 * WGS84_EP2) * (d**4) / 24.0
        + (61.0 + 90.0 * t1 + 298.0 * c1 + 45.0 * t1 * t1 - 252.0 * WGS84_EP2 - 3.0 * c1 * c1) * (d**6) / 720.0
    )
    lon = UTM44_LON0_RAD + (
        d
        - (1.0 + 2.0 * t1 + c1) * (d**3) / 6.0
        + (5.0 - 2.0 * c1 + 28.0 * t1 - 3.0 * c1 * c1 + 8.0 * WGS84_EP2 + 24.0 * t1 * t1) * (d**5) / 120.0
    ) / cos_p

    return math.degrees(lat), math.degrees(lon)

ORIGIN_UTM_E, ORIGIN_UTM_N = wgs84_to_utm44n(ORIGIN_LAT, ORIGIN_LON)

def latlon_to_unity_xz(lat_deg, lon_deg):
    e, n = wgs84_to_utm44n(lat_deg, lon_deg)
    return round(e - ORIGIN_UTM_E, 3), round(n - ORIGIN_UTM_N, 3)

def verify_projection_roundtrip():
    test_pts = [(10.9254, 79.8380), (10.9150, 79.8250), (10.9380, 79.8480)]
    max_err_m = 0.0
    for lat, lon in test_pts:
        e, n = wgs84_to_utm44n(lat, lon)
        lat2, lon2 = utm44n_to_wgs84(e, n)
        e2, n2 = wgs84_to_utm44n(lat2, lon2)
        err = math.hypot(e - e2, n - n2)
        if err > max_err_m:
            max_err_m = err
    return max_err_m
