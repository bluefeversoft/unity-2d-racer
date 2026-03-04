# 2D Top-Down Racer — Unity Course

A complete 2D top-down racing game built from scratch in Unity, taught across a **YouTube series**. This repo contains everything you need to follow along.

---

## What's in This Branch

You're on **`main`** — the starter branch. It contains:

- All **sprite assets** (cars, track, background, oil slick)
- Audio files

There are **no scripts here**. That's intentional — you'll write them yourself, episode by episode.

---

## Branch Structure

Each episode has its own branch containing all the code written **up to and including that lesson**. If you fall behind, want to skip ahead, or need to check your work, just switch branches.


To jump to a specific lesson:
```bash
git checkout lesson-5
```

To compare what changed between two lessons:
```bash
git diff lesson-4..lesson-5
```

---

## What You'll Build

A fully featured 2D top-down racer with:

- **Physics-based car handling** — acceleration, friction, and speed-sensitive steering tuned via ScriptableObjects
- **Spline-based track** — draw circuits with Unity Splines; waypoints and colliders are generated automatically
- **AI opponents with personality** — CPU cars have skill levels that affect their racing line, reaction speed, and messiness
- **Full race lifecycle** — countdown, lap validation with checkpoints, standings, and a grace timer for stragglers
- **Oil slick hazards** — pooled oil patches spawned along the track cause cars to spin out
- **Audio** — engine pitch that reacts to speed, crash sounds, music, and a finish fanfare
- **Persistent best lap times** — scores saved to disk and displayed on the track selection menu
- **Multi-track main menu** — clickable track cards with hover effects and your best time per track

---

## 🛠️ Prerequisites

- **Unity 6** (or 2022 LTS+)
- **2D URP** project template
- Packages (installed during the series): Input System, Splines, TextMeshPro

---
