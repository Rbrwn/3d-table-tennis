# TV / Couch Performance Checklist for Unity Pong

## Graphics Settings (Edit → Project Settings → Quality)
- Set active Quality level to "Medium" or create a "TV" preset
- **Shadow Distance**: 15 (pong table is small — no need for 150)
- **Shadow Cascades**: 1
- **Pixel Light Count**: 1
- Disable **Soft Shadows** → use Hard Shadows
- **Anisotropic Textures**: Per Texture (not Forced On)

## Camera
- **Target Frame Rate**: Application.targetFrameRate = 60  (add in GameManager Awake)
- **Camera Clipping Far**: set to 30 — you don't need to render the horizon
- If using Post Processing, disable **Ambient Occlusion** and **Bloom** at runtime for low-end TVs

## Physics (Edit → Project Settings → Physics)
- **Fixed Timestep**: 0.02 (50 Hz) is fine for pong
- Keep the ball layer on a dedicated Physics Layer with only Ball↔Table, Ball↔Paddle, Ball↔Wall collisions active — saves CPU

## Render Pipeline Tip
If on URP (likely, Unity 6):
- URP Asset → **Rendering** → disable Depth Texture if not used
- URP Asset → **Shadows** → Main Light Shadow Resolution: 512 (not 2048)
- Turn off **HDR** if TV target is SDR

## Resolution for TV
- In Player Settings → Resolution: **1920×1080** fullscreen
- Set **VSync Count** = 1 (locks to 60fps on 60Hz TV, prevents tearing)
- For 4K TVs: render at 1080p, let the TV upscale — Unity's Dynamic Resolution or fixed 1080p target

## Input for Couch Play
- Use **Input System** package → add Gamepad bindings alongside keyboard
- Each player mapped to Left/Right stick Y-axis for paddle movement
