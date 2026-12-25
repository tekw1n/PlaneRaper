---
name: verify
description: Check that PlaneRaper works after a change - EditMode tests, and a short gameplay video of the real scene played by a bot. Use before every commit or PR, and when the user asks "çalışıyor mu", "test et", "testleri çalıştır", "video göster", "kontrol et".
---

# Verify the game

Run from the repo root. Report real numbers; name every step you could not run and why.
`~/.local/lib/unity-compat` holds `libxml2.so.2` and ICU 74, which Unity needs on this Ubuntu.

## 1. EditMode tests (always, about 40 seconds)

```sh
out=$(mktemp -d)
LD_LIBRARY_PATH=~/.local/lib/unity-compat ~/.local/bin/unity test --mode EditMode --non-interactive --no-banner \
  --timeout 300 -o "$out/results.xml" . > "$out/log.txt" 2>&1; echo "exit $?"
grep -oE '<test-run [^>]*' "$out/results.xml" | grep -oE ' (total|passed|failed|skipped)="[0-9]+"' | xargs
```

Exit 0 and `failed=0` is a pass. No `results.xml` means that the code did not compile or the editor has the project open: read `log.txt`.
Never close the user's editor; ask them to do it. Add `--filter <name>` to run one test class while you work.

## 2. Gameplay video (any change to gameplay, visuals, HUD or scenes, 1 to 2 minutes)

```sh
.claude/skills/verify/record.sh 12
```

It plays the real scene in a temporary copy of the project and fails on a compile error, on an error in the console, or when
the bot scores nothing. It prints the score and two paths. After a code change, let step 1
finish first: a copy taken while Unity compiles loses its scripts and the recording fails with a `NullReferenceException`.

1. Open `sheet.png` with Read and check it yourself: ships, bullets, background, HUD, nothing missing or pink.
2. Show the video to the user: `ffplay -v error -loop 0 -x 450 -y 800 <gameplay.mp4>` in the background.
3. When the user has seen it, stop the player you started and delete the whole `~/.cache/planeraper-video.*` folder of that run.

Recordings start from the same random seed, but the score still varies a little. The first Reactor comes at about 35 seconds
and the first Shooter at about 49, so record 60 (the most, about 2 minutes) when the change is about them.
The video has no sound, and the bot does not dodge or use slow-motion: say so when the change is about one of these.

How the game feels under a finger and how fast it runs can only be checked on a phone. Ask the user.
