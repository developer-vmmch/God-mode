# ROAD NETWORK GRAPH (PHASE 07.1D & 07.1G)

- **Graph Size:** `18` nodes, `23` bidirectional edges in `Assets/Resources/KaraikaduMapData.json`.
- **Road Classes:** `Main`, `Coastal`, `Bridge`, `Secondary`, `Lane`.
- **Mehazode Clearance:** Nodes carry a `mehazode` boolean (`true` on wide avenues/bridges/coastal roads; `false` on narrow lanes like `research` and `safehouse`) respected when `NavigationProfile == NavigationProfile.Mehazode`.
- **River Crossings:** All North–South routes across Arasalar River (`Z ≈ -220m`) route through `bridge_c_n`/`bridge_c_s` (`X = 0m`) or `bridge_e_n`/`bridge_e_s` (`X = 680m`).
