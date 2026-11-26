# 3D Pong — Unity 6 Complete Setup Guide

---

## 1. Scene Hierarchy (Create in this exact order)

```
OutdoorsScene
├── Main Camera
├── Directional Light
├── Floor                  (Plane)
├── Ball                   (Sphere)
├── Paddle1                (Cube — Player)
├── Paddle2                (Cube — AI)
├── WallTop                (Cube)
├── WallBottom             (Cube)
├── GoalLeft               (Empty GameObject)
├── GoalRight              (Empty GameObject)
├── --- Managers ---
│   ├── GameManager        (Empty GameObject)
│   └── ScoreManager       (Empty GameObject)
└── Canvas                 (UI → Canvas)
    ├── Player1ScoreText   (UI → TextMeshPro)
    ├── Player2ScoreText   (UI → TextMeshPro)
    ├── DashText           (UI → TextMeshPro, shows " — ")
    └── WinText            (UI → TextMeshPro, hidden by default)
```

---

## 2. Tags to Create

Go to **Edit → Project Settings → Tags and Layers → Tags**:

| Tag Name   | Used On           |
|------------|-------------------|
| `Ball`     | Ball              |
| `Paddle`   | Paddle1, Paddle2  |
| `Goal`     | GoalLeft, GoalRight|
| `Wall`     | WallTop, WallBottom|

---

## 3. Physics Material — Create FIRST

### Create: `Assets/BouncyBall.physicMaterial`

Right-click in Assets → **Create → Physic Material** (Unity 6 still uses this name).

| Property              | Value     |
|-----------------------|-----------|
| Dynamic Friction      | 0         |
| Static Friction       | 0         |
| Bounciness            | 1         |
| Friction Combine      | Minimum   |
| Bounce Combine        | Maximum   |

**Apply this material to:**
- Ball → SphereCollider → Material
- WallTop → BoxCollider → Material
- WallBottom → BoxCollider → Material
- Paddle1 → BoxCollider → Material
- Paddle2 → BoxCollider → Material

---

## 4. GameObject Setup — Exact Settings

### 4A. Floor (Plane)

| Property       | Value                |
|----------------|----------------------|
| Position       | (0, 0, 0)           |
| Rotation       | (0, 0, 0)           |
| Scale          | (2, 1, 1)           |
| Tag            | Untagged             |

- The default Plane is 10×10 units. Scale (2,1,1) = 20×10 play area.
- Remove or keep MeshCollider (ball won't hit it since Y is frozen).

### 4B. Ball (Sphere)

| Property         | Value              |
|------------------|--------------------|
| Position         | (0, 0.5, 0)       |
| Rotation         | (0, 0, 0)         |
| Scale            | (0.5, 0.5, 0.5)   |
| Tag              | **Ball**           |

**Rigidbody (Add Component → Rigidbody):**

| Property                 | Value                          |
|--------------------------|--------------------------------|
| Mass                     | 1                              |
| Use Gravity              | ❌ (unchecked)                 |
| Linear Damping (Drag)    | 0                              |
| Angular Damping          | 0                              |
| Interpolation            | Interpolate                    |
| Collision Detection      | Continuous                     |
| Constraints → Freeze Pos | ☑ Y                            |
| Constraints → Freeze Rot | ☑ X, ☑ Y, ☑ Z                 |

**SphereCollider:**

| Property     | Value               |
|--------------|----------------------|
| Material     | BouncyBall          |
| Is Trigger   | ❌ (unchecked)      |

**Script: BallController**

| Field              | Value  |
|--------------------|--------|
| Initial Speed      | 12     |
| Max Speed          | 20     |
| Speed Increase     | 0.5    |
| Launch Delay       | 1.5    |
| Rb                 | (self) |

### 4C. Paddle1 — Player (Cube)

| Property       | Value              |
|----------------|---------------------|
| Position       | (-9, 0.75, 0)      |
| Rotation       | (0, 0, 0)          |
| Scale          | (0.5, 1.5, 3)      |
| Tag            | **Paddle**         |

**Rigidbody (Add Component → Rigidbody):**

| Property       | Value         |
|----------------|---------------|
| Is Kinematic   | ☑ (checked)   |
| Use Gravity    | ❌            |

**BoxCollider:**

| Property     | Value               |
|--------------|----------------------|
| Material     | BouncyBall          |
| Is Trigger   | ❌ (unchecked)      |

**Script: PaddleController**

| Field            | Value            |
|------------------|------------------|
| Move Speed       | 10               |
| Min Z            | -4.5             |
| Max Z            | 4.5              |
| Move Up Key      | W                |
| Move Down Key    | S                |
| Ball Controller  | → drag Ball here |

### 4D. Paddle2 — AI (Cube)

| Property       | Value              |
|----------------|---------------------|
| Position       | (9, 0.75, 0)       |
| Rotation       | (0, 0, 0)          |
| Scale          | (0.5, 1.5, 3)      |
| Tag            | **Paddle**         |

**Rigidbody:** Same as Paddle1 (Kinematic, no gravity).

**BoxCollider:** Same as Paddle1 (BouncyBall material, not trigger).

**Script: AIController**

| Field              | Value             |
|--------------------|-------------------|
| Move Speed         | 8                 |
| Reaction Distance  | 3                 |
| Dead Zone          | 0.2               |
| Min Z              | -4.5              |
| Max Z              | 4.5               |
| Ball Transform     | → drag Ball here  |
| Ball Controller    | → drag Ball here  |

### 4E. WallTop (Cube)

| Property       | Value               |
|----------------|----------------------|
| Position       | (0, 0.75, 5.5)      |
| Rotation       | (0, 0, 0)           |
| Scale          | (20, 1.5, 1)        |
| Tag            | **Wall**             |

**BoxCollider:**

| Property     | Value           |
|--------------|-----------------|
| Material     | BouncyBall      |
| Is Trigger   | ❌              |

No Rigidbody needed (static collider).

### 4F. WallBottom (Cube)

| Property       | Value               |
|----------------|----------------------|
| Position       | (0, 0.75, -5.5)     |
| Rotation       | (0, 0, 0)           |
| Scale          | (20, 1.5, 1)        |
| Tag            | **Wall**             |

Same collider settings as WallTop.

### 4G. GoalLeft (Empty GameObject)

| Property       | Value               |
|----------------|----------------------|
| Position       | (-11, 0.75, 0)      |
| Rotation       | (0, 0, 0)           |
| Tag            | **Goal**             |

**BoxCollider (Add Component → Box Collider):**

| Property     | Value              |
|--------------|--------------------|
| Is Trigger   | ☑ (CHECKED)        |
| Size         | (1, 3, 12)         |
| Center       | (0, 0, 0)          |

**Script: Goal**

| Field            | Value                    |
|------------------|--------------------------|
| Side             | Left                     |
| Ball Controller  | → drag Ball here         |
| Score Manager    | → drag ScoreManager here |

### 4H. GoalRight (Empty GameObject)

| Property       | Value               |
|----------------|----------------------|
| Position       | (11, 0.75, 0)       |
| Rotation       | (0, 0, 0)           |
| Tag            | **Goal**             |

**BoxCollider:**

| Property     | Value              |
|--------------|--------------------|
| Is Trigger   | ☑ (CHECKED)        |
| Size         | (1, 3, 12)         |
| Center       | (0, 0, 0)          |

**Script: Goal**

| Field            | Value                    |
|------------------|--------------------------|
| Side             | Right                    |
| Ball Controller  | → drag Ball here         |
| Score Manager    | → drag ScoreManager here |

### 4I. Main Camera

| Property       | Value                |
|----------------|----------------------|
| Position       | (0, 16, -8)         |
| Rotation       | (60, 0, 0)          |

This gives the classic angled 3D Pong view.

---

## 5. Managers Setup

### ScoreManager (Empty GameObject)

**Script: ScoreManager**

| Field              | Value                         |
|--------------------|-------------------------------|
| Player1 Score Text | → drag Player1ScoreText here  |
| Player2 Score Text | → drag Player2ScoreText here  |
| Score To Win       | 5                             |
| Win Text           | → drag WinText here           |

### GameManager (Empty GameObject)

**Script: GameManager**

| Field            | Value                       |
|------------------|-----------------------------|
| Ball Controller  | → drag Ball here            |
| Score Manager    | → drag ScoreManager here    |
| Restart Key      | R                           |

---

## 6. Canvas & UI Setup

1. **Create**: GameObject → UI → Canvas
2. Set **Canvas → Render Mode** to **Screen Space — Overlay**
3. Add a **Canvas Scaler** component: UI Scale Mode = **Scale With Screen Size**, Reference Resolution = **1920 × 1080**

### Player1ScoreText (TextMeshPro)

| Property       | Value                  |
|----------------|------------------------|
| Text           | 0                      |
| Font Size      | 72                     |
| Alignment      | Center                 |
| Anchor         | Top Left               |
| Position       | (−200, −50, 0)        |
| Width × Height | 200 × 100             |
| Color          | White                  |

### Player2ScoreText (TextMeshPro)

| Property       | Value                  |
|----------------|------------------------|
| Text           | 0                      |
| Font Size      | 72                     |
| Alignment      | Center                 |
| Anchor         | Top Right              |
| Position       | (200, −50, 0)         |
| Width × Height | 200 × 100             |
| Color          | White                  |

### DashText (TextMeshPro)

| Property       | Value                  |
|----------------|------------------------|
| Text           | —                      |
| Font Size      | 72                     |
| Alignment      | Center                 |
| Anchor         | Top Center             |
| Position       | (0, −50, 0)           |

### WinText (TextMeshPro)

| Property       | Value                  |
|----------------|------------------------|
| Text           | (empty)                |
| Font Size      | 60                     |
| Alignment      | Center                 |
| Anchor         | Middle Center          |
| Position       | (0, 0, 0)             |
| Width × Height | 600 × 100             |
| Color          | Yellow                 |
| **Active**     | ❌ (uncheck in Inspector) |

---

## 7. Project Settings

### Physics Settings (Edit → Project Settings → Physics)

| Setting                     | Value     |
|-----------------------------|-----------|
| Default Solver Iterations   | 6 (default) |
| Default Contact Offset      | 0.01      |
| Bounce Threshold            | **0.1**   |

> **Critical**: Lower the Bounce Threshold from the default (2) to **0.1** so that low-speed collisions still bounce. Without this, the ball may "stick" to walls.

---

## 8. Script Import Checklist

1. Copy all `.cs` files into `Assets/Scripts/`
2. Wait for Unity to compile (no errors in Console)
3. Attach scripts to GameObjects as listed above
4. Wire ALL serialized references in the Inspector

---

## 9. Controls

| Key   | Action              |
|-------|----------------------|
| W     | Player paddle up     |
| S     | Player paddle down   |
| R     | Restart game         |

---

## 10. Common Mistakes Checklist

| # | Mistake | Fix |
|---|---------|-----|
| 1 | Ball passes through paddles | Set Collision Detection to **Continuous** on Ball Rigidbody |
| 2 | Ball slows down over time | `EnforceConstantSpeed()` in FixedUpdate normalizes velocity every frame |
| 3 | Ball floats off floor | Freeze Y position in Rigidbody constraints + `ClampYPosition()` |
| 4 | Ball doesn't bounce off walls | Apply BouncyBall PhysicMaterial to both Ball AND Wall colliders, set Bounce Combine to **Maximum** |
| 5 | Low-speed bounces fail | Set **Physics → Bounce Threshold** to 0.1 in Project Settings |
| 6 | Goals don't detect ball | GoalLeft/GoalRight BoxCollider **IsTrigger must be checked** |
| 7 | Ball tag not set | Ball must have tag `Ball` — create it in Tags settings first |
| 8 | Score doesn't update | Check that ScoreManager has TextMeshProUGUI references wired in Inspector |
| 9 | Paddle moves through walls | Adjust minZ/maxZ values on PaddleController/AIController to stay inside walls |
| 10 | Duplicate ScoreManager singletons | Only one ScoreManager in scene — Singleton destroys duplicates |
| 11 | `using TMPro` error | Install TextMeshPro: Window → TextMeshPro → Import TMP Essential Resources |
| 12 | Ball launches straight sideways | `LaunchBall()` guarantees minimum Z component in direction |
| 13 | Paddle collision ignored | Paddles need Rigidbody (even if kinematic) for collision detection with Rigidbody ball |
| 14 | `linearVelocity` not found | Unity 6 uses `linearVelocity` — older Unity uses `velocity`. These scripts use Unity 6 API. |
| 15 | Goal triggers not firing | Ball needs a Rigidbody for OnTriggerEnter to fire on trigger colliders |

---

## 11. Quick Test Steps

1. Press **Play**
2. Ball should sit at center for 1.5 seconds, then launch
3. Use **W/S** to move left paddle
4. AI paddle should track the ball
5. Ball should bounce off walls and paddles with no speed loss
6. When ball passes a paddle and enters a goal zone, score should update
7. After scoring, ball resets to center and relaunches
8. First to 5 points triggers win message
9. Press **R** to restart at any time

---

## 12. Architecture Diagram

```
GameManager
  ├── references → BallController, ScoreManager
  └── handles restart

ScoreManager (Singleton)
  ├── tracks Player1Score, Player2Score
  ├── updates TextMeshProUGUI
  └── checks win condition

BallController
  ├── owns Rigidbody physics
  ├── LaunchBall() / ResetBall()
  ├── EnforceConstantSpeed() in FixedUpdate
  └── DeflectBall() called by paddles

PaddleController (Player)
  ├── reads Input (W/S)
  ├── clamps position
  └── OnCollisionEnter → calls BallController

AIController (AI)
  ├── tracks ball Z position
  ├── clamps position
  └── OnCollisionEnter → calls BallController

Goal (×2: Left, Right)
  ├── OnTriggerEnter detects Ball tag
  ├── calls ScoreManager.AddScore()
  └── calls BallController.ResetBall()
```

No FindObjectOfType. No magic numbers. All references are serialized.
