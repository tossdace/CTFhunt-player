# ProcessHunt CTF — Player (Participant)

The participant-side launcher for **ProcessHunt CTF 2.0**. You get a folder, run `ProcessHunt.exe`, and have 15 minutes to find a suspicious process, trace it to its folder, locate a `.dat` evidence file, decode the Base64 flag, and tell the presenter. First valid flag wins.

This repo contains only what you need to play — no answer keys, no presenter tools, no other participants' data.

---

## What's Inside

```
ProcessHuntCTF-PLAYER/
├── ProcessHunt.exe            # Challenge launcher (self-contained, ~184 MB)
├── Worker.exe                 # Background worker (renamed at runtime, ~79 MB)
├── PlayerConfig.json          # Challenge settings (clues, timing, process names)
├── Documentation/
│   └── Player-Instructions.md # Step-by-step guide with screenshots
└── SOURCE_CODE/
    ├── ProcessHuntCTF.Player/ # WPF launcher (C#, .NET 8)
    ├── ProcessHuntCTF.Worker/ # Harmless background process
    └── ProcessHuntCTF.Shared/ # Common models, crypto, timer logic
```

---

## How to Play

1. **Get your folder** from the presenter — named like `ProcessHunt_Player_PH2A1B3C4D/`
2. **Run** `ProcessHunt.exe` (double-click, no install)
3. **Click ▶️ START CHALLENGE** — timer starts immediately
4. **Open Task Manager** (`Ctrl+Shift+Esc`) → **Details** tab
5. **Find the weird process** — fictional game name like `GameCacheWorker.exe`, `TextureIndexDemo.exe`, etc.
6. **Right-click → Open file location**
7. **Find the `.dat` file** — only one in that folder, random name like `cache_a1b2c3d4.dat`
8. **Open in Notepad** — you'll see a Base64 string
9. **Decode it** (PowerShell or `certutil`):
   ```powershell
   $b64 = Get-Content "filename.dat" -Raw
   [Text.Encoding]::UTF8.GetString([Convert]::FromBase64String($b64))
   ```
   or
   ```cmd
   certutil -decode filename.dat out.txt
   type out.txt
   ```
10. **Copy the flag** — format is `CTF{...exact...string...}`
11. **Tell the presenter** your Participant ID (shown on the launcher) and the flag

---

## Automatic Clues

| Time | Clue |
|------|------|
| **0:00** | **CTF HAS STARTED!** — full instructions |
| **5:00** | **CLUE 1**: "Have you checked Task Manager?" |
| **10:00** | **CLUE 2**: "Look for something unfamiliar that appeared when the challenge started" |
| **12:00** | **CLUE 3**: "Maybe you can right-click the suspicious program and find where it is located?" |
| **13:30** | **CLUE 4**: "The flag code might be hiding inside a file with the .dat extension" |
| **15:00** | **TIME'S UP!** — challenge ends |

> Clues appear even if you haven't closed the previous one. Timer never pauses.

---

## Allowed Tools (Built-in Windows Only)

- ✅ **Task Manager** (`Ctrl+Shift+Esc`) — your primary tool
- ✅ **File Explorer** — navigate to the process folder
- ✅ **Notepad** — view the `.dat` file
- ✅ **PowerShell** — decode Base64 (see above)
- ✅ **Command Prompt** — `certutil -decode`
- ✅ **Windows Search** — search for `.dat` files

---

## NOT Needed (Don't Waste Time)

- ❌ Ghidra, IDA Pro, reverse engineering tools
- ❌ Wireshark, network analyzers
- ❌ Debuggers (x64dbg, WinDbg, etc.)
- ❌ Kernel tools or drivers
- ❌ Administrator privileges
- ❌ Third-party forensic software
- ❌ Internet access (fully offline)

---

## Pro Tips

1. **Use the Details tab** in Task Manager, not Processes
2. **Sort by "Image Name"** to spot unfamiliar names fast
3. **The process appears when you click START** — it wasn't there before
4. **Right-click → Open file location** is the key move
5. **Only one `.dat` file** exists in that directory
6. **Base64 is encoding, not encryption** — standard Windows tools decode it
7. **Flag format is always** `CTF{...}` — copy exactly including braces
8. **Submit immediately** when you have it — first valid wins

---

## Common Mistakes

| Mistake | Fix |
|---------|-----|
| Using Processes tab instead of Details | Switch to **Details** tab |
| Looking for "malware-like" names | Name is **fictional game-related** (e.g., `GameCacheWorker`) |
| Can't find `.dat` file | Right-click process → **Open file location** |
| Base64 decode gives garbage | Use PowerShell `[Convert]::FromBase64String()` |
| Flag rejected | Copy **exactly** including `CTF{` and `}` |
| Timer ran out | Work faster! First valid submission wins |

---

## Winning

- **First valid flag submission wins**
- Ranking by submission timestamp (millisecond precision)
- Presenter verifies using private answer key
- Results exported to CSV after competition

---

## Need Help?

1. Tell the presenter your **Participant ID** (shown on the launcher)
2. Describe what you've tried
3. Presenter can reset your challenge if needed

---

## Quick Reference

```
SHORTCUTS:
  Ctrl+Shift+Esc  → Task Manager
  Win+E           → File Explorer
  Win+X → A       → PowerShell (Admin not needed)

POWERSHELL DECODE:
  $b64 = Get-Content "file.dat" -Raw
  [Text.Encoding]::UTF8.GetString([Convert]::FromBase64String($b64))

CERTUTIL DECODE:
  certutil -decode file.dat out.txt
  type out.txt

FLAG FORMAT:  CTF{...exact...string...}
```

---

**Good luck. Investigate. Trace. Recover.** 🎯

---

## Credits

UI and application **made by tossdace**.