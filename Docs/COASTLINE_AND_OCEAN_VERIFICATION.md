# COASTLINE AND OCEAN VERIFICATION (PHASE 08.1)

- **OSM Coastline:** `3` real OpenStreetMap coastline ways imported from `Tools/GIS/raw_karaikal_osm.osm` (`79.825..79.862`).
- **3D Separation:** `Karaikadu_500m_Ground` and `Karaikadu_2km_BaseTerrain` end at `X = +245m` and `Z >= -198m` so green terrain never covers the sandy beach (`X = +245m..+300m`), Bay of Bengal (`X = +280m..+2400m`), or Arasalar River (`Z = -220m`).
- **Ocean & Physics:** `KaraikaduOceanURP.shader` with depth gradient, Fresnel, specular, and shoreline foam + `WaterVolume` trigger colliders on `BayOfBengal_Ocean` and `ArasalarRiver_Channel`.
