# HAIR AND CLOTHING PHYSICS

**Project:** POWER UNKNOWN (CSVS IT Tech)

## Secondary Spring Dynamics (`SecondarySpringBone.cs`)
- Implements lightweight damped spring-damper simulation in `LateUpdate` for secondary bone chains (hair strands, cape/cloth attachments, and tactical accessories).
- Avoids heavy cloth-mesh solver overhead on Intel UHD Graphics 630 (`AvgFrameMs=16.72`, `GCMemMB=9`).
