# POWER UNKNOWN — GOOGLE FLOW CINEMATIC PIPELINE
**Motion Comic & AI Story Cutscene Integration Guide**  
**Credit Balance:** 800+ Google Flow Credits (Preserved / Strict Approval Required)  
**Component:** `Assets/Scripts/Cinematics/CinematicManager.cs`  

---

## 1. Credit Protection Policy

**MANDATORY RULE:** Under no circumstances may automated development scripts, agents, or background tasks consume Google Flow credits. The 800+ credit reserve is strictly allocated for founder-approved AAA marketing trailers and flagship story cinematics.

---

## 2. Zero-Cost Motion Comic Pipeline

To deliver compelling story cinematics without spending credits or money, **POWER UNKNOWN** utilizes a high-impact **Motion Comic Architecture** inspired by *Max Payne* and *Infamous*:

```
[ Private Source Comic ] ───► [ High-Res Panel Extraction ] ───► [ 2.5D Layer Separation ]
(D:\Development\...)          (Photoshop / GIMP / Inkscape)       (Foreground, Hero, Background)
                                                                               │
                                                                               ▼
[ In-Game Unity Cutscene ] ◄─── [ Subtitle Synchronization ] ◄─── [ Blender 2.5D Camera Pan ]
(CinematicManager.cs)           (Tamil Voiceover + English)       (Parallax, Camera Shake, FX)
```

### Step 1: Panel Ingestion
Panels from Martin Lourduraj's *Power Unknown: The Intro* are ingested from the private vault:
`D:\Development\PowerUnknown-Private\StorySource\Power Unknown The Intro.pdf`.

### Step 2: 2.5D Parallax Separation
Panels are split into three image planes:
1. **Background Layer:** Karaikadu sky, asteroid entry smoke, destroyed buildings.
2. **Subject Layer:** Officer Lourduraj, Arul Raj, Water Girl in dynamic comic poses.
3. **Foreground / Particle Layer:** Smoke, flying sparks, falling debris, rain droplets.

### Step 3: Parallax Camera Animation
Exported to Unity or rendered to lightweight WebM/MP4 video clips where a virtual camera executes slow dramatic pans, zooms, and focal shifts across the comic panels.

---

## 3. Bilingual Audio & Subtitle Integration

Tamil audio and dialogue is the primary narrative language of Karaikadu, paired with clean English subtitles:

```csharp
var cutscene = new CutsceneSequence
{
    sequenceID = "PROLOGUE_ASTEROID_FALL",
    allowSkip = true,
    minWatchTimeBeforeSkip = 1.5f,
    subtitles = new List<SubtitleLine>
    {
        new SubtitleLine
        {
            timeStamp = 0.0f,
            duration = 4.0f,
            textTamil = "காரைக்காடு அமைதியாகத்தான் இருந்தது... 2030 வரை.",
            textEnglish = "Karaikadu was peaceful... until 2030."
        },
        new SubtitleLine
        {
            timeStamp = 4.2f,
            duration = 5.0f,
            textTamil = "வானத்திலிருந்து விழுந்த விண்கல் நம் விதியை மாற்றி எழுதியது.",
            textEnglish = "The meteorite that fell from the sky rewrote our destiny."
        }
    }
};
CinematicManager.Instance.PlayCutscene(cutscene);
```

---

## 4. Google Flow Credit Allocation Strategy (Future Use)

When founder Martin Lourduraj explicitly greenlights Google Flow credit expenditure:
- **Cinematic 1 (50 Credits):** The 2030 Asteroid Impact Sequence (Full CGI cinematic).
- **Cinematic 2 (75 Credits):** The 2040 Titan Awakening at Karaikadu Deep Crater.
- **Cinematic 3 (75 Credits):** Mehazode Deployment and Drop from Police Carrier.
- **Cinematic 4 (100 Credits):** Operation Glassing & Operation Freeze climax.
- **Remaining Reserve:** Preserved for game launch promotional trailer.
