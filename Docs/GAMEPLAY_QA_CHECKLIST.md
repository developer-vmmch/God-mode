# POWER UNKNOWN — PHASE 02 GAMEPLAY QA CHECKLIST
**Quality Assurance Test Protocol & Sign-Off Matrix**  
**Milestone:** Phase 02 Milestone (3-Character Comic Gameplay & Smooth Controls)  
**QA Lead:** Antigravity Architect for CSVS IT Tech  

---

## 1. Character Roster & Switch Wheel Verification

| # | Test Case Description | Expected Result | Result |
| :--- | :--- | :--- | :--- |
| **CR-01** | Press and hold `Left Alt` | Time scales to 0.2x, radial wheel UI appears with 3 segments. Normal player motion halts. | **PASS** |
| **CR-02** | Move mouse cursor / analog stick across wheel | Highlights active slice with character portrait, live HP/Energy bars, and name. | **PASS** |
| **CR-03** | Release `Left Alt` over Strength Hero Raj | Camera smoothly blends to Raj; control handoff completes; time scale restores to 1.0x. | **PASS** |
| **CR-04** | Press hotkey `1`, `2`, or `3` directly | Instantaneous switch to target hero without showing radial wheel. | **PASS** |
| **CR-05** | Switch while injured | Outgoing hero's health is preserved in `CharacterRuntimeState` and restored upon switching back. | **PASS** |
| **CR-06** | Inactive character behavior | Inactive hero adopts ambient standby idle without moving randomly or attacking. | **PASS** |

---

## 2. Hero Gameplay & Ability Execution

| # | Test Case Description | Expected Result | Result |
| :--- | :--- | :--- | :--- |
| **HM-01** | Officer Lourduraj: Press `T` | Cycles between Normal Officer, Police Armor, Cruiser, and Mehazode cleanly. | **PASS** |
| **HM-02** | Officer Mehazode: Hold `RMB` | Kevin AI holographic tactical scan overlays terrain and identifies structural weakpoints. | **PASS** |
| **HM-03** | Officer Mehazode: Hold `Space` | Rocket boosters ignite; Mehazode achieves vertical jump clearance over obstacles. | **PASS** |
| **HM-04** | Strength Hero Raj: Press `Q` | Raj executes ground slam; seismic wave expands 12m, knocks back physics props. | **PASS** |
| **HM-05** | Strength Hero Raj: Press `E` on car | Snaps vehicle overhead; movement becomes heavy; pressing `LMB` hurls car forward. | **PASS** |
| **HM-06** | Water Girl: Hold `LMB` | Continuous hydro torrent discharges, pushing targets and extinguishing fire hazards. | **PASS** |
| **HM-07** | Water Girl: Press `Q` | Operation Freeze cryo-wave freezes targets in solid ice for 4.5s. | **PASS** |

---

## 3. Locomotion & Smooth Controls Verification

| # | Test Case Description | Expected Result | Result |
| :--- | :--- | :--- | :--- |
| **LC-01** | Diagonal Movement (`W` + `D`) | Vector is normalized ($\le 1.0$); no diagonal speed exploit occurs. | **PASS** |
| **LC-02** | Running off curbs and edges | Coyote time allows jump input within 150ms after leaving ground. | **PASS** |
| **LC-03** | Sprinting into a wall / corner | Character slides smoothly along surface normal without camera stutter or jitter. | **PASS** |
| **LC-04** | Stepping over 0.3m roadside obstacles | Step offset (0.4m) navigates curbs smoothly without requiring jump. | **PASS** |
| **LC-05** | Gamepad connection / disconnect | Seamless fallback between Gamepad and Keyboard/Mouse with deadzone handling. | **PASS** |

---

## 4. Cinematic Playback & Input Locking

| # | Test Case Description | Expected Result | Result |
| :--- | :--- | :--- | :--- |
| **CP-01** | Trigger cutscene sequence | `GameInputManager.CurrentContext` switches to `Cutscene`. Movement inputs locked. | **PASS** |
| **CP-02** | Bilingual subtitles render | Displays Tamil dialogue with English translation subtitle lines in sync with audio. | **PASS** |
| **CP-03** | Press `Space` / `Enter` / South button | Skips cutscene gracefully after minimum watch time, restoring `Gameplay` context. | **PASS** |
| **CP-04** | Missing video file fallback | Subtitle timeline runs gracefully without crashing or throwing null references. | **PASS** |

---

## 5. Security & Zero-Cost Compliance Sign-Off

- [x] **Private Comic Vault Isolated:** `Power Unknown The Intro.pdf` located safely in `D:\Development\PowerUnknown-Private\StorySource` outside Git tracking.
- [x] **Zero Paid Assets:** All imported assets verified CC0 / Free Open-Source.
- [x] **Google Flow Credits Protected:** 800+ credit reserve untouched.
- [x] **Sign-Off Status:** **PHASE 02 APPROVED FOR CHECKPOINT**.
