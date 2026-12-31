# Pong

A recreation of the classic Pong built in Unity.

## Features

- 1 player (against the CPU) or 2 players
- First to 11 points wins
- Title, pause and game over screens, all keyboard driven
- Sound effects with an on/off option
- Pixel art font, black background, 960 x 600

## Controls

| Action | Keys |
|---|---|
| Left paddle | W / S |
| Right paddle (2 players) | Up / Down arrows |
| Menu navigation | W / S or arrows |
| Select | Enter |
| Pause | Esc |

## Tech

- Unity 6.7 (6000.7.1f1), Universal 2D template
- Input System, TextMeshPro, 2D physics (Rigidbody2D and Collider2D)

## How it was built

1. **Project setup:** Unity `.gitignore`, `.gitattributes` (LF line endings, binary assets) and `.editorconfig` (code style).
2. **Court:** orthographic camera of size 5 (16 x 10 units), top and bottom walls, center line and two paddles.
3. **Paddles:** kinematic Rigidbody2D moved with `MovePosition` in `FixedUpdate`. Each paddle has its own serialized `InputAction`.
4. **Ball:** dynamic Rigidbody2D with no gravity, continuous collision detection and a bouncy, frictionless Physics Material 2D. The bounce threshold was lowered to 0.01.
5. **Goals and scoring:** trigger colliders behind each side report to `GameManager`. The ball serves toward whoever conceded.
6. **CPU:** follows the ball's height at a capped speed (`cpuSpeed`).
7. **Menus:** panels on one Canvas in a single scene.
8. **Audio:** retro sounds made with [sfxr.me](https://sfxr.me), played with `PlayOneShot`.

## Scripts

| Script | Responsibility |
|---|---|
| `GameManager` | Score, win condition, menus, pause and sound toggle |
| `Paddle` | Player input and CPU movement |
| `Ball` | Serving, bounce angle, speed and hit sounds |
| `Goal` | Detects points |

## Web build

1. **File > Build Profiles**, select **Web** and switch platform.
2. Set the default canvas to 960 x 600 in **Player Settings > Resolution and Presentation**.
3. In **Publishing Settings**, use Gzip compression with **Decompression Fallback**.
4. Build to `Builds/Web` and upload the whole folder.

## Credits

- Font: [Public Pixel](https://www.fontspace.com/public-pixel-font-f72305) by GGBotNet (CC0)
