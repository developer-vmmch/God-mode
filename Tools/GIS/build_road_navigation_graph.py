import math
from collections import defaultdict
from project_geographic_coordinates import latlon_to_unity_xz

HIGHWAY_WIDTHS = {
    "trunk": 14.0,
    "primary": 12.0,
    "secondary": 10.0,
    "tertiary": 8.5,
    "residential": 6.5,
    "unclassified": 6.0,
    "service": 4.5,
    "footway": 2.5,
    "path": 2.0,
    "track": 3.5,
}

def build_navigation_graph(parsed):
    osm_nodes = parsed["nodes"]
    roads = parsed["roads"]

    # 1. Project all referenced road nodes to UTM44N local metres & deduplicate within 1.5m grid
    projected_nodes = {}
    ref_counts = defaultdict(int)
    for r in roads:
        refs = r["nodeRefs"]
        for i, nid in enumerate(refs):
            ref_counts[nid] += 1
            if i == 0 or i == len(refs) - 1:
                ref_counts[nid] += 1  # endpoints are always graph vertices

    def get_or_project(nid):
        if nid not in projected_nodes:
            n = osm_nodes[nid]
            x, z = latlon_to_unity_xz(n["lat"], n["lon"])
            projected_nodes[nid] = {"id": f"osm_{nid}", "name": n["tags"].get("name", ""), "x": x, "z": z}
        return projected_nodes[nid]

    graph_nodes = {}
    edges = []
    polylines = []

    for r in roads:
        hw = r["tags"].get("highway", "unclassified")
        width = HIGHWAY_WIDTHS.get(hw, 6.0)
        is_bridge = r["tags"].get("bridge", "no") not in ("no", "false", "0")
        oneway_tag = r["tags"].get("oneway", "no")
        is_oneway = oneway_tag in ("yes", "true", "1")
        is_reverse_oneway = oneway_tag == "-1"

        pedestrian_ok = hw not in ("motorway", "trunk_link")
        vehicle_ok = hw not in ("footway", "path", "steps", "pedestrian")
        mehazode_ok = width >= 8.0

        refs = r["nodeRefs"]
        pts = [get_or_project(nid) for nid in refs]
        polylines.append({
            "osmId": r["osmId"],
            "roadClass": hw,
            "name": r["tags"].get("name", ""),
            "width": width,
            "bridge": is_bridge,
            "points": [{"x": p["x"], "z": p["z"]} for p in pts],
        })

        # Split way at intersection/junction nodes (ref_counts > 1)
        seg_start = 0
        for i in range(1, len(refs)):
            if ref_counts[refs[i]] > 1 or i == len(refs) - 1:
                a_id = f"osm_{refs[seg_start]}"
                b_id = f"osm_{refs[i]}"
                if a_id == b_id:
                    seg_start = i
                    continue

                for idx in (seg_start, i):
                    nid = refs[idx]
                    p = projected_nodes[nid]
                    gid = f"osm_{nid}"
                    if gid not in graph_nodes:
                        graph_nodes[gid] = {
                            "id": gid,
                            "name": r["tags"].get("name", "") or gid,
                            "x": p["x"],
                            "z": p["z"],
                            "roadClass": "Bridge" if is_bridge else hw,
                            "mehazode": mehazode_ok,
                        }

                # Compute actual polyline segment length in metres
                seg_len = 0.0
                for k in range(seg_start, i):
                    seg_len += math.hypot(pts[k + 1]["x"] - pts[k]["x"], pts[k + 1]["z"] - pts[k]["z"])

                from_id, to_id = (b_id, a_id) if is_reverse_oneway else (a_id, b_id)
                edges.append({
                    "id": f"e_{r['osmId']}_{seg_start}_{i}",
                    "from": from_id,
                    "to": to_id,
                    "oneway": is_oneway or is_reverse_oneway,
                    "roadClass": hw,
                    "width": width,
                    "lengthMetres": round(seg_len, 2),
                    "bridge": is_bridge,
                    "pedestrian": pedestrian_ok,
                    "vehicle": vehicle_ok,
                    "mehazode": mehazode_ok,
                })
                seg_start = i

    # Connected component count (undirected)
    adj = defaultdict(list)
    for e in edges:
        adj[e["from"]].append(e["to"])
        adj[e["to"]].append(e["from"])
    visited = set()
    components = 0
    for gid in graph_nodes:
        if gid in visited:
            continue
        components += 1
        stack = [gid]
        while stack:
            cur = stack.pop()
            if cur in visited:
                continue
            visited.add(cur)
            stack.extend(adj[cur])

    return list(graph_nodes.values()), edges, polylines, components
