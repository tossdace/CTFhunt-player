# PLAYER INSTRUCTIONS - PROCESS HUNT CTF 2.0

**Participant Guide - Digital Forensics Challenge**

---

## 🎯 Welcome to PROCESS HUNT CTF 2.0!

You have 15 minutes to complete a digital forensics investigation. Your mission:

1. **Discover** a suspicious process running on this computer
2. **Trace** it to its executable location
3. **Find** a hidden evidence file (`.dat` extension)
4. **Decode** the Base64-encoded flag inside
5. **Submit** the flag to the presenter

**First valid submission wins!**

---

## 🚀 Getting Started

### 1. Run the Challenge
- Open your `ProcessHunt_Player_<YOUR_ID>/` folder
- Double-click **`ProcessHunt.exe`**
- You'll see the PROCESS HUNT CTF 2.0 launcher

### 2. Start the Timer
- Click **▶️ START CHALLENGE**
- The 15-minute countdown begins immediately
- Clues will appear automatically at set intervals

### 3. Your Screen Shows
- **Participant ID** - Your unique identifier (e.g., `PH2A1B3C4D`)
- **Challenge ID** - This session's unique challenge
- **Time Remaining** - Large countdown timer
- **Progress Bar** - Visual time indicator
- **Instructions** - Basic guidance

---

## 🔍 Investigation Steps

### Step 1: Open Task Manager
Press **Ctrl + Shift + Esc** to open Task Manager.

### Step 2: Go to Details Tab
Click the **Details** tab (not Processes) - this shows all running processes with full executable names.

### Step 3: Find the Suspicious Process
Look for a process with an **unfamiliar, game-like name**, such as:
- `GameCacheWorker.exe`
- `PixelShaderHelper.exe`
- `TextureIndexDemo.exe`
- `FrameSyncWorker.exe`
- `RenderCacheDemo.exe`
- `AudioCacheHelper.exe`
- `AssetLoaderDemo.exe`
- `GameTelemetryDemo.exe`
- `ShaderCompileWorker.exe`
- `LauncherCacheHelper.exe`

> **Tip**: The process name is randomly selected for each participant. It will NOT be a standard Windows process like `svchost.exe`, `explorer.exe`, or `chrome.exe`.

### Step 4: Open File Location
1. Right-click the suspicious process
2. Select **Open file location**
3. File Explorer opens to the process executable's directory

### Step 5: Find the .dat File
In that directory, look for a file with a `.dat` extension, such as:
- `cache_a1b2c3d4.dat`
- `data_x9y8z7w6.dat`
- `config_m5n4b3v2.dat`
- `temp_q1w2e3r4.dat`
- `buffer_t7y8u9i0.dat`
- `index_p9o8i7u6.dat`
- `log_l5k4j3h2.dat`
- `state_g1f2d3s4.dat`

> **Tip**: The filename is randomly generated. There will be only one `.dat` file in that directory.

### Step 6: Read the .dat File
1. Double-click the `.dat` file (opens in Notepad)
2. Or right-click → **Open with** → **Notepad**
3. You'll see a long Base64-encoded string, like:
   ```
   Q1RGe2FCY0RlRmdoSWhqS2xNb09xUnN0VXZ3WGl5Wn0=
   ```

### Step 7: Decode the Base64 Flag
The flag is encoded in **Base64** (not encrypted - just encoded). Use Windows built-in tools:

#### Method A: PowerShell (Recommended)
```powershell
# Option 1: Direct from file
$encoded = Get-Content "filename.dat" -Raw
[System.Text.Encoding]::UTF8.GetString([Convert]::FromBase64String($encoded))

# Option 2: Copy-paste the string
[System.Text.Encoding]::UTF8.GetString([Convert]::FromBase64String("Q1RGe2FCY0RlRmdoSWhqS2xNb09xUnN0VXZ3WGl5Wn0="))
```

#### Method B: Command Prompt (certutil)
```cmd
certutil -decode filename.dat decoded.txt
type decoded.txt
```

#### Method C: PowerShell One-Liner (Copy-Paste)
```powershell
powershell -c "[Text.Encoding]::UTF8.GetString([Convert]::FromBase64String((Get-Content 'filename.dat' -Raw)))"
```

### Step 8: Recover the Flag
The decoded flag will be in format:
```
CTF{aBcDeFgHiJkLmNoPqRsTuVwXyZ}
```

**Copy this exact string including `CTF{` and `}`**

### Step 9: Submit to Presenter
Tell the presenter:
1. Your **Participant ID** (shown on the launcher)
2. Your **decoded flag** (e.g., `CTF{aBcDeFgHiJkLmNoPqRsTuVwXyZ}`)

The presenter will verify and record your submission time.

---

## ⏰ Automatic Clues

Clues appear automatically at these times (you don't need to do anything):

| Time | Clue |
|------|------|
| **0:00** | **CTF HAS STARTED!** - Opening instructions |
| **5:00** | **CLUE 1**: "Have you checked Task Manager?" |
| **10:00** | **CLUE 2**: "Look for something unfamiliar that appeared when the challenge started" |
| **12:00** | **CLUE 3**: "Maybe you can right-click the suspicious program and find where it is located?" |
| **13:30** | **CLUE 4**: "The flag code might be hiding inside a file with the .dat extension" |
| **15:00** | **TIME'S UP!** - Challenge ends |

> **Note**: Clues appear even if previous popup is still open. Timer never pauses.

---

## 🛠️ Allowed Tools

You may use any **built-in Windows tools**:

- ✅ **Task Manager** (Ctrl+Shift+Esc) - Primary investigation tool
- ✅ **File Explorer** - Navigate to process location
- ✅ **Notepad** - View .dat file contents
- ✅ **PowerShell** - Decode Base64
- ✅ **Command Prompt** - Use `certutil -decode`
- ✅ **Search** - Windows search for .dat files

---

## ❌ NOT Required

You do **NOT** need (and should not use):
- ❌ Ghidra, IDA Pro, or reverse engineering tools
- ❌ Wireshark or network analyzers
- ❌ Debuggers (x64dbg, WinDbg, etc.)
- ❌ Kernel tools or drivers
- ❌ Administrator privileges
- ❌ Third-party forensic software
- ❌ Internet access (challenge is fully offline)

---

## ⚡ Pro Tips

1. **Use Details tab** in Task Manager, not Processes tab
2. **Sort by "Image Name"** to spot unfamiliar names quickly
3. **The process appears when you click START** - it wasn't there before
4. **Right-click → Open file location** is the key step
5. **Only one .dat file** exists in that directory
6. **Base64 is encoding, not encryption** - standard Windows tools decode it
7. **Flag format is always** `CTF{...}` - copy exactly including braces
8. **Submit immediately** when you have the flag - first valid wins!

---

## 🚫 Common Mistakes

| Mistake | Solution |
|---------|----------|
| Using Processes tab instead of Details | Switch to **Details** tab in Task Manager |
| Looking for "malware-like" names | Name is **fictional game-related** (e.g., `GameCacheWorker`) |
| Can't find .dat file | Right-click process → **Open file location** |
| Base64 decode gives garbage | Use PowerShell `[Convert]::FromBase64String()` |
| Flag rejected | Copy **exactly** including `CTF{` and `}` |
| Timer ran out | Work faster! First valid submission wins |

---

## 🏆 Winning

- **First valid flag submission wins**
- Ranking by submission timestamp (millisecond precision)
- Presenter verifies using private answer key
- Results exported to CSV after competition

---

## 🆘 Need Help?

If something isn't working:
1. Tell the presenter your Participant ID
2. Describe what you've tried
3. Presenter can reset your challenge if needed

---

## 📋 Quick Reference Card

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

**Good luck! Investigate. Trace. Recover.** 🎯

---

*PROCESS HUNT CTF 2.0 - Digital Forensics Competition Platform*