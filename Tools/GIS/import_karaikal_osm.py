import hashlib
import json
import os
import xml.etree.ElementTree as ET
from datetime import datetime, timezone

RAW_OSM_PATH = r"D:\Development\CSVS-GodMode\Tools\GIS\raw_karaikal_osm.osm"
PARSED_OUT_PATH = r"D:\Development\CSVS-GodMode\Tools\GIS\parsed_karaikal_osm.json"

def sha256_file(path):
    h = hashlib.sha256()
    with open(path, "rb") as f:
        for chunk in iter(lambda: f.read(65536), b""):
            h.update(chunk)
    return h.hexdigest().upper()

def parse_osm():
    tree = ET.parse(RAW_OSM_PATH)
    root = tree.getroot()

    bounds_el = root.find("bounds")
    bounds = {}
    if bounds_el is not None:
        bounds = {
            "minlat": float(bounds_el.attrib["minlat"]),
            "minlon": float(bounds_el.attrib["minlon"]),
            "maxlat": float(bounds_el.attrib["maxlat"]),
            "maxlon": float(bounds_el.attrib["maxlon"]),
        }

    nodes = {}
    landmarks = []
    invalid_geometries = 0

    for n in root.findall("node"):
        nid = n.attrib["id"]
        lat = float(n.attrib["lat"])
        lon = float(n.attrib["lon"])
        if not (-90.0 <= lat <= 90.0 and -180.0 <= lon <= 180.0):
            invalid_geometries += 1
            continue
        tags = {t.attrib["k"]: t.attrib["v"] for t in n.findall("tag")}
        nodes[nid] = {"id": nid, "lat": lat, "lon": lon, "tags": tags}

        if any(k in tags for k in ("amenity", "place", "tourism", "shop", "historic")) and "name" in tags:
            landmarks.append({
                "osmId": nid,
                "name": tags["name"],
                "lat": lat,
                "lon": lon,
                "category": tags.get("amenity") or tags.get("place") or tags.get("tourism") or tags.get("shop") or "landmark",
            })

    roads = []
    waterways = []
    coastline = []
    buildings = []
    railways = []
    landuse = []

    for w in root.findall("way"):
        wid = w.attrib["id"]
        nd_refs = [nd.attrib["ref"] for nd in w.findall("nd") if nd.attrib["ref"] in nodes]
        if len(nd_refs) < 2:
            invalid_geometries += 1
            continue
        tags = {t.attrib["k"]: t.attrib["v"] for t in w.findall("tag")}

        entry = {"osmId": wid, "nodeRefs": nd_refs, "tags": tags}
        if "highway" in tags:
            roads.append(entry)
        elif tags.get("natural") == "coastline":
            coastline.append(entry)
        elif "waterway" in tags or tags.get("natural") == "water":
            waterways.append(entry)
        elif "building" in tags:
            buildings.append(entry)
        elif "railway" in tags:
            railways.append(entry)
        elif "landuse" in tags or "leisure" in tags:
            landuse.append(entry)

    payload = {
        "sourceUrl": "https://api.openstreetmap.org/api/0.6/map?bbox=79.825,10.905,79.862,10.942",
        "license": "ODbL 1.0 (OpenStreetMap contributors)",
        "acquiredUtc": datetime.now(timezone.utc).isoformat(),
        "rawSha256": sha256_file(RAW_OSM_PATH),
        "bounds": bounds,
        "counts": {
            "totalNodes": len(nodes),
            "roads": len(roads),
            "waterways": len(waterways),
            "coastline": len(coastline),
            "buildings": len(buildings),
            "railways": len(railways),
            "landuse": len(landuse),
            "landmarks": len(landmarks),
            "invalidGeometries": invalid_geometries,
        },
        "nodes": nodes,
        "roads": roads,
        "waterways": waterways,
        "coastline": coastline,
        "buildings": buildings,
        "railways": railways,
        "landuse": landuse,
        "landmarks": landmarks,
    }

    with open(PARSED_OUT_PATH, "w", encoding="utf-8") as f:
        json.dump(payload, f)
    print(f"[07.2A/B] Imported OSM: {payload['counts']}")

if __name__ == "__main__":
    parse_osm()
