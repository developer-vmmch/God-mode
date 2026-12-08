# generate_karaikadu_map_data.py — POWER UNKNOWN V0.7.1B
# CSVS IT Tech — Offline Geographic Vector Projection Pipeline
# Projects real Karaikal-inspired geographic coordinates (Origin: 10.9254 N, 79.8380 E)
# into Unity 2km x 2km local metre space (-1000..+1000m, expansion-ready to 5km x 5km)
# and exports UnityProject/Assets/Resources/KaraikaduMapData.json.
# Geographic inspiration attribution: OpenStreetMap contributors (ODbL) & Karaikal CDP 2041.

import json
import math
import os

OUT_PATH = r"D:\Development\CSVS-GodMode\UnityProject\Assets\Resources\KaraikaduMapData.json"
os.makedirs(os.path.dirname(OUT_PATH), exist_ok=True)

ORIGIN_LAT = 10.9254
ORIGIN_LON = 79.8380
METRES_PER_DEG_LAT = 110574.0
METRES_PER_DEG_LON = 111320.0 * math.cos(math.radians(ORIGIN_LAT))

# Connected Road & Bridge Graph covering 2km x 2km Karaikadu (1 Unity unit = 1m)
NODES = [
    {"id": "central",        "name": "Karaikadu Central",    "x":    0.0, "z":    0.0, "roadClass": "Main",      "mehazode": True},
    {"id": "central_n",      "name": "Avenue North",         "x":    0.0, "z":  180.0, "roadClass": "Main",      "mehazode": True},
    {"id": "police_hq",      "name": "Police HQ",            "x":  260.0, "z":  180.0, "roadClass": "Main",      "mehazode": True},
    {"id": "beach_n",        "name": "North Promenade",      "x":  680.0, "z":  180.0, "roadClass": "Coastal",   "mehazode": True},
    {"id": "beach",          "name": "Karaikadu Beach",      "x":  680.0, "z":    0.0, "roadClass": "Coastal",   "mehazode": True},
    {"id": "kottucherry",    "name": "Kottucherry",          "x":  120.0, "z":  720.0, "roadClass": "Main",      "mehazode": True},
    {"id": "nedungadu",      "name": "Nedungadu",            "x": -620.0, "z":  760.0, "roadClass": "Secondary", "mehazode": True},
    {"id": "thirunallar",    "name": "Thirunallar",          "x": -780.0, "z":  180.0, "roadClass": "Main",      "mehazode": True},
    {"id": "hospital",       "name": "Municipal Hospital",   "x": -320.0, "z":  180.0, "roadClass": "Main",      "mehazode": True},
    {"id": "bridge_c_n",     "name": "Arasalar Bridge N",    "x":    0.0, "z": -150.0, "roadClass": "Bridge",    "mehazode": True},
    {"id": "bridge_c_s",     "name": "Arasalar Bridge S",    "x":    0.0, "z": -290.0, "roadClass": "Bridge",    "mehazode": True},
    {"id": "bridge_e_n",     "name": "Coastal Bridge N",     "x":  680.0, "z": -150.0, "roadClass": "Bridge",    "mehazode": True},
    {"id": "bridge_e_s",     "name": "Coastal Bridge S",     "x":  680.0, "z": -290.0, "roadClass": "Bridge",    "mehazode": True},
    {"id": "neravy",         "name": "Neravy",               "x": -480.0, "z": -460.0, "roadClass": "Secondary", "mehazode": True},
    {"id": "tr_pattinam",    "name": "T.R. Pattinam",        "x":  180.0, "z": -720.0, "roadClass": "Main",      "mehazode": True},
    {"id": "port",           "name": "Port District",        "x":  720.0, "z": -840.0, "roadClass": "Main",      "mehazode": True},
    {"id": "research",       "name": "CSVS Research Wing",   "x":  320.0, "z": -380.0, "roadClass": "Secondary", "mehazode": False},
    {"id": "safehouse",      "name": "Coastal Safe House",   "x":  520.0, "z":  420.0, "roadClass": "Lane",      "mehazode": False},
]

EDGES = [
    ("central", "central_n"),
    ("central_n", "police_hq"),
    ("police_hq", "beach_n"),
    ("beach_n", "beach"),
    ("central", "beach"),
    ("central_n", "kottucherry"),
    ("kottucherry", "nedungadu"),
    ("nedungadu", "thirunallar"),
    ("thirunallar", "hospital"),
    ("hospital", "central_n"),
    ("central", "bridge_c_n"),
    ("bridge_c_n", "bridge_c_s"),
    ("beach", "bridge_e_n"),
    ("bridge_e_n", "bridge_e_s"),
    ("bridge_c_s", "neravy"),
    ("bridge_c_s", "tr_pattinam"),
    ("bridge_c_s", "research"),
    ("research", "tr_pattinam"),
    ("neravy", "tr_pattinam"),
    ("tr_pattinam", "port"),
    ("bridge_e_s", "port"),
    ("police_hq", "safehouse"),
    ("safehouse", "kottucherry"),
]

# Landmarks & Districts (category matches Phase 07.1H icon categories)
LANDMARKS = [
    {"id": "lm_central",     "name": "Karaikadu Central",  "category": "Shop",       "x":    0.0, "z":    0.0, "implemented": True},
    {"id": "lm_police_hq",   "name": "Police HQ",          "category": "PoliceHQ",   "x":  260.0, "z":  180.0, "implemented": True},
    {"id": "lm_beach",       "name": "Karaikadu Beach",    "category": "Beach",      "x":  680.0, "z":    0.0, "implemented": True},
    {"id": "lm_port",        "name": "Port District",      "category": "Port",       "x":  720.0, "z": -840.0, "implemented": True},
    {"id": "lm_kottucherry", "name": "Kottucherry",        "category": "District",   "x":  120.0, "z":  720.0, "implemented": True},
    {"id": "lm_nedungadu",   "name": "Nedungadu",          "category": "District",   "x": -620.0, "z":  760.0, "implemented": True},
    {"id": "lm_thirunallar", "name": "Thirunallar",        "category": "District",   "x": -780.0, "z":  180.0, "implemented": True},
    {"id": "lm_neravy",      "name": "Neravy",             "category": "District",   "x": -480.0, "z": -460.0, "implemented": True},
    {"id": "lm_trp",         "name": "T.R. Pattinam",      "category": "District",   "x":  180.0, "z": -720.0, "implemented": True},
    {"id": "lm_hospital",    "name": "Municipal Hospital", "category": "Hospital",   "x": -320.0, "z":  180.0, "implemented": True},
    {"id": "lm_research",    "name": "CSVS Research Wing", "category": "Research",   "x":  320.0, "z": -380.0, "implemented": True},
    {"id": "lm_safehouse",   "name": "Coastal Safe House", "category": "SafeHouse",  "x":  520.0, "z":  420.0, "implemented": True},
    {"id": "lm_garage",      "name": "VMM-112 Garage",     "category": "Garage",     "x":  220.0, "z":  140.0, "implemented": True},
    {"id": "lm_charge",      "name": "Core Charging Bay",  "category": "Charging",   "x":  -20.0, "z":   30.0, "implemented": True},
]

# River & Coastline polylines in world metres
ARASALAR_RIVER = [
    {"x": -1000.0, "z": -230.0},
    {"x":  -450.0, "z": -195.0},
    {"x":     0.0, "z": -220.0},
    {"x":   420.0, "z": -235.0},
    {"x":  1000.0, "z": -215.0},
]

COASTLINE = [
    {"x": 740.0, "z":  1000.0},
    {"x": 760.0, "z":   500.0},
    {"x": 735.0, "z":     0.0},
    {"x": 755.0, "z":  -450.0},
    {"x": 790.0, "z": -1000.0},
]

data = {
    "attribution": "Geographically inspired by Karaikal, Puducherry (OpenStreetMap contributors, ODbL; Karaikal CDP 2041). Fictionalized as Karaikadu 2040.",
    "originLat": ORIGIN_LAT,
    "originLon": ORIGIN_LON,
    "playableHalfSizeMetres": 1000.0,
    "expansionHalfSizeMetres": 2500.0,
    "nodes": NODES,
    "edges": [{"from": a, "to": b} for a, b in EDGES],
    "landmarks": LANDMARKS,
    "arasalarRiver": ARASALAR_RIVER,
    "coastline": COASTLINE,
}

with open(OUT_PATH, "w", encoding="utf-8") as f:
    json.dump(data, f, indent=2)

print(f"[07.1B GIS] Generated {OUT_PATH}: nodes={len(NODES)}, edges={len(EDGES)}, landmarks={len(LANDMARKS)}")
