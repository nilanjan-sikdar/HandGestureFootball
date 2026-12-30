# ⚽ Quad Soccer — 4-Player Gesture-Controlled Browser Football

A fast-paced, 4-way symmetrical arcade football game built for the browser (**Unity WebGL** + **MediaPipe Hands**). Four players guard four goalposts on each side of a rectangular arena—supported by automated AI Goalkeepers—and battle to score on the other three goals using real-time hand gestures.

Designed for instant browser play with zero downloads, working seamlessly on **PC** (laptop webcams) and **Mobile** (landscape webcam or swipe/tilt fallback).

---

## 🎮 Core Gameplay & Rules

- **4-Way Symmetrical Arena:** Non-stop action with zero downtime—every player defends their own quadrant while hunting for angles on three opponent goals.
- **5-Hearts Elimination Mode:**
  - Every player starts with **5 Hearts**.
  - Conceding a goal costs **-1 Heart** and awards the scorer **+1 Point**.
  - At **0 Hearts**, your goalpost seals shut (eliminated), and the remaining players fight until one winner stands.
- **AI Goalkeepers:** Each goalpost is guarded by a lightweight C# FSM + trajectory-prediction AI keeper, preventing defense fatigue so players can focus on positioning, rebounds, and shooting.
- **Dual Camera Modes:**
  - **Isometric View:** Classic arcade overview of the entire 4-goal arena.
  - **Local Player-Behind View:** Automatically rotates the camera so your goal is always at the bottom of the screen.

---

## 🙌 Controls (MediaPipe Hands + Fallbacks)

| Input / Gesture | Action |
| :--- | :--- |
| **Tilt Palm Left / Right** | Slide your player along your defensive quadrant |
| **Forward Push / Flick** | Kick the ball with power toward an opponent's goal |
| **Raise Two Hands / Fist Clench** | Activate a temporary Speed Burst or Power Shield |
| **PC Fallback** | `Arrow Keys` / `A`, `D` to move, `Space` to kick, `Shift` for boost |
| **Mobile Fallback** | Landscape webcam tracking or on-screen swipe/tilt controls |

---

## 🏗️ Architecture & Tech Stack

```text
┌──────────────────────────────┐        SendMessage()        ┌──────────────────────────────┐
│   Browser (index.html)       │  ────────────────────────▶  │   Unity WebGL (WASM / C#)    │
│  • MediaPipe HandLandmarker  │   "handX,isFlick,boost"     │  • GestureReceiver.cs        │
│  • Webcam / Mobile Camera    │       (30–60 FPS)           │  • AIGoalkeeper.cs (FSM)     │
└──────────────────────────────┘                             │  • 4-Player Arena & Netcode  │
                                                             └──────────────────────────────┘
```

- **Engine:** Unity (C#, WebGL Export)
- **Hand Tracking:** MediaPipe Tasks Vision (`@mediapipe/tasks-vision` JS)
- **Multiplayer:** WebSocket-based networking (Unity Netcode for GameObjects)
- **AI Goalkeeper:** Pure physics/math local-space trajectory prediction + 4-state FSM (`Idle`, `Tracking`, `Intercepting`, `Diving`) with a single `0.0–1.0` difficulty slider
- **Deployment:** Static HTTPS hosting (AWS S3 + CloudFront / GitHub Pages)

---

## 🚀 Getting Started

> **Note:** Do not open `index.html` via `file://`—browsers block WebGL and webcam (`getUserMedia`) access on local file paths.

1. **Clone the repository:**
   ```bash
   git clone [https://github.com/your-username/quad-soccer.git](https://github.com/your-username/quad-soccer.git)
   cd quad-soccer
   ```

2. **Build for WebGL in Unity:**
   - Open the project in Unity.
   - Go to **File → Build Settings → WebGL → Build**.

3. **Run locally over HTTP:**
   ```bash
   cd BuildFolder
   npx serve .
   # or: python3 -m http.server 8000
   ```

4. Open `http://localhost:8000`, allow camera access, and play!

---

## 📄 License

MIT License — feel free to fork, customize, and build upon this project.
