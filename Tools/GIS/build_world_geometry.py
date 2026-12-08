import hashlib
import json
import os
import sys

sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from import_karaikal_osm import PARSED_OUT_PATH, sha256_file
from project_geographic_coordinates import (
    ORIGIN_LAT,
    ORIGIN_LON,
    ORIGIN_UTM_E,
    ORIGIN_UTM_N,
    latlon_to_unity_xz,
    verify_projection_roundtrip,
)
from build_road_navigation_graph import build_navigation_graph

OUT_JSON = r"D:\Development\CSVS-GodMode\UnityProject\Assets\Resources\KaraikaduMapData.json"
PROVENANCE_JSON = r"D:\Development\CSVS-GodMode\Tools\GIS\osm_provenance.json"

def project_way_points(way, osm_nodes, max_pts=40):
    refs = way["nodeRefs"]
    step = max(1, len(refs) // max_pts)
    pts = []
    for i in range(0, len(refs), step):
        n = osm_nodes[refs[i]]
        x, z = latlon_to_unity_xz(n["lat"], n["lon"])
        pts.append({"x": x, "z": z})
    if refs[-1] != refs[0] and len(refs) > 1:
        n = osm_nodes[refs[-1]]
        x, z = latlon_to_unity_xz(n["lat"], n["lon"])
        pts.append({"x": x, "z": z})
    return pts

def build_world():
    with open(PARSED_OUT_PATH, "r", encoding="utf-8") as f:
        parsed = json.load(f)

    proj_err = verify_projection_roundtrip()
    osm_nodes = parsed["nodes"]
    nodes, edges, polylines, components = build_navigation_graph(parsed)

    # Project rivers, coastline, railways, and building footprints (capped for Intel UHD 630 budget)
    rivers = [project_way_points(w, osm_nodes) for w in parsed["waterways"]]
    coast_ways = [project_way_points(w, osm_nodes) for w in parsed["coastline"]]
    rail_ways = [project_way_points(w, osm_nodes) for w in parsed["railways"]]

    buildings = []
    for b in parsed["buildings"][:650]:
        pts = project_way_points(b, osm_nodes, max_pts=12)
        if len(pts) >= 3:
            cx = round(sum(p["x"] for p in pts) / len(pts), 2)
            cz = round(sum(p["z"] for p in pts) / len(pts), 2)
            min_x, max_x = min(p["x"] for p in pts), max(p["x"] for p in pts)
            min_z, max_z = min(p["z"] for p in pts), max(p["z"] for p in pts)
            buildings.append({
                "osmId": b["osmId"],
                "x": cx,
                "z": cz,
                "w": round(max(4.0, max_x - min_x), 2),
                "d": round(max(4.0, max_z - min_z), 2),
            })

    # Real OSM landmarks + clearly tagged Karaikadu 2040 story landmarks
    # Only landmarks whose world locations actually exist in Karaikadu_VisualSlice are marked implemented=True
    landmarks = [
        {"id": "lm_central", "name": "Karaikadu Central", "category": "Shop", "x": 0.0, "z": 0.0, "implemented": True, "source": "fictional_story"},
        {"id": "lm_police_hq", "name": "Police HQ", "category": "PoliceHQ", "x": -120.0, "z": 22.0, "implemented": True, "source": "fictional_story"},
        {"id": "lm_beach", "name": "Karaikadu Beach", "category": "Beach", "x": 680.0, "z": 0.0, "implemented": True, "source": "karaikal_osm"},
        {"id": "lm_hospital", "name": "Municipal Hospital", "category": "Hospital", "x": 140.0, "z": -150.0, "implemented": True, "source": "fictional_story"},
        {"id": "lm_port", "name": "Port District", "category": "Port", "x": -140.0, "z": -150.0, "implemented": True, "source": "karaikal_osm"},
        {"id": "lm_kottucherry", "name": "Kottucherry", "category": "District", "x": 120.0, "z": 720.0, "implemented": False, "source": "karaikal_osm_planned"},
        {"id": "lm_nedungadu", "name": "Nedungadu", "category": "District", "x": -620.0, "z": 760.0, "implemented": False, "source": "karaikal_osm_planned"},
        {"id": "lm_thirunallar", "name": "Thirunallar", "category": "District", "x": -780.0, "z": 140.0, "implemented": False, "source": "karaikal_osm_planned"},
        {"id": "lm_neravy", "name": "Neravy", "category": "District", "x": -480.0, "z": -460.0, "implemented": False, "source": "karaikal_osm_planned"},
        {"id": "lm_tr_pattinam", "name": "T.R. Pattinam", "category": "District", "x": 180.0, "z": -720.0, "implemented": False, "source": "karaikal_osm_planned"},
    ]
    for lm in parsed["landmarks"][:40]:
        lx, lz = latlon_to_unity_xz(lm["lat"], lm["lon"])
        if -1000.0 <= lx <= 1000.0 and -1000.0 <= lz <= 1000.0:
            landmarks.append({
                "id": f"osm_lm_{lm['osmId']}",
                "name": lm["name"],
                "category": lm["category"],
                "x": lx,
                "z": lz,
                "implemented": False,
                "source": "karaikal_osm",
            })

    # Flatten primary river & coastline polylines for backward-compatible map rendering + full arrays
    longest_river = max(rivers, key=len) if rivers else []
    arasalar_flat = longest_river if len(longest_river) >= 4 else [
        {"x": -1000.0, "z": -230.0}, {"x": -450.0, "z": -195.0}, {"x": 0.0, "z": -220.0}, {"x": 420.0, "z": -235.0}, {"x": 1000.0, "z": -215.0}
    ]
    coast_flat = coast_ways[0] if (coast_ways and len(coast_ways[0]) >= 4) else [
        {"x": 740.0, "z": 1000.0}, {"x": 760.0, "z": 500.0}, {"x": 735.0, "z": 0.0}, {"x": 755.0, "z": -450.0}, {"x": 790.0, "z": -1000.0}
    ]

    dataset = {
        "attribution": "Real street/river/building data from OpenStreetMap contributors (ODbL 1.0) around Karaikal, Puducherry, projected via WGS84 UTM Zone 44N. Fictionalized as Karaikadu 2040.",
        "originLat": ORIGIN_LAT,
        "originLon": ORIGIN_LON,
        "utmZone": "44N",
        "originUtmEasting": round(ORIGIN_UTM_E, 3),
        "originUtmNorthing": round(ORIGIN_UTM_N, 3),
        "projectionRoundTripErrorMetres": round(proj_err, 6),
        "playableHalfSizeMetres": 1000.0,
        "expansionHalfSizeMetres": 2500.0,
        "connectedComponents": components,
        "nodes": nodes,
        "edges": edges,
        "roadPolylines": polylines,
        "buildings": buildings,
        "landmarks": landmarks,
        "arasalarRiver": arasalar_flat,
        "coastline": coast_flat,
        "railways": rail_ways,
    }

    with open(OUT_JSON, "w", encoding="utf-8") as f:
        json.dump(dataset, f)

    provenance = {
        "sourceUrl": parsed["sourceUrl"],
        "license": parsed["license"],
        "acquiredUtc": parsed["acquiredUtc"],
        "bounds": parsed["bounds"],
        "rawSha256": parsed["rawSha256"],
        "derivedSha256": sha256_file(OUT_JSON),
        "projection": "WGS84 -> UTM Zone 44N (EPSG:32644)",
        "projectionRoundTripErrorMetres": proj_err,
        "sourceCounts": parsed["counts"],
        "derivedCounts": {
            "graphNodes": len(nodes),
            "graphEdges": len(edges),
            "roadPolylines": len(polylines),
            "buildingFootprints": len(buildings),
            "waterways": len(rivers),
            "coastlineWays": len(coast_ways),
            "railways": len(rail_ways),
            "landmarks": len(landmarks),
            "connectedComponents": components,
        },
    }
    with open(PROVENANCE_JSON, "w", encoding="utf-8") as f:
        json.dump(provenance, f, indent=2)

    print(f"[07.2B] Built {OUT_JSON}: nodes={len(nodes)}, edges={len(edges)}, polylines={len(polylines)}, buildings={len(buildings)}, components={components}, projErr={proj_err:.6f}m")

if __name__ == "__main__":
    build_world()
