# 3D Table Tennis (Unity)

A 3D take on Pong built in Unity 6 with C#. You play against an AI opponent on a ping-pong table, with power-ups, multi-ball, and a full menu flow.

![Gameplay](docs/gameplay.gif)

## Features
- **Single-player vs. AI.** The opponent paddle follows the ball with a capped move speed and a dead zone so it doesn't jitter.
- **Angle-based paddle deflection.** Where the ball hits the paddle sets its return angle, up to about 42 degrees at the edges (see `BallController.DeflectBall`).
- **Ball speed ramps up** by 0.5 units every paddle hit, capped at a max speed, and stays constant between hits.
- **Six power-ups:** Speed Boost, Multi-Ball (spawns 2 extra balls), Big Paddle, Shrink Opponent, Slow Motion, Ghost Ball.
- **Scenes:** main menu, two play areas (indoor and outdoor), pause menu, and a results screen.

## Controls
| Key | Action |
| --- | --- |
| W / S | Move paddle |
| Esc | Pause |

## How the deflection works
When the ball touches a paddle, I measure how far from the paddle's center it hit, as a fraction of the paddle's height (-0.5 to +0.5). That fraction sets the sideways part of the new direction:

```csharp
float hitPoint = (ball.z - paddle.z) / paddleHeight; // -0.5 .. 0.5
float angle = hitPoint * 0.75f;                     // ~42° max
Vector3 dir = new Vector3(xDirection, 0f, angle).normalized;
```

A center hit goes back nearly straight; an edge hit goes back at a sharp angle, which is what lets a player aim.

## Project layout
- `Assets/*.cs` - core gameplay: ball, paddles, AI, goals, score, menus
- `Assets/files/` - power-up system
- `Assets/New/` - audio and camera helpers

## Running it
Open the folder in **Unity 6000.2** through Unity Hub, open `Assets/MainMenu.unity`, and press Play.

## Credits
- Ping-pong racket model: BrossLabs (Unity Asset Store)
- Table model generated with Meshy AI
- Background music: royalty-free track by ncprime
- UI text: TextMesh Pro
