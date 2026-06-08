# GD-6 Novikov One Button Game

Unity prototype for laboratory work 6.

## Game

**One Button Fruit Slash** is a small Fruit Ninja style arcade prototype.

Mechanic in one sentence: the player holds one input and swipes across the screen to slice flying fruit while avoiding bombs.

## Controls

- Hold left mouse button / touch screen and swipe to slice.
- Gameplay uses only one action: hold and swipe.
- `Esc` opens the pause menu.

## Core loop

1. Fruit and bombs fly from the bottom of the screen.
2. The player slices fruit with a swipe.
3. Each sliced fruit gives `+1` score.
4. Missing fruit removes one life.
5. Slicing a bomb removes one life.
6. The player can restart and try to beat the previous score.

## UI

- Main menu with start and quit.
- In-game score indicator.
- Lives indicator.
- Pause menu with resume, restart, and quit.
- Game over panel with final score and restart.

## Custom generated sprites

Put generated PNG files into `Assets/Resources/Sprites` and set Texture Type to `Sprite (2D and UI)` in Unity.

Expected names:

- `apple.png`
- `orange.png`
- `lemon.png`
- `watermelon.png`
- `bomb.png`
- `background.png`

If a sprite is missing, the game uses a generated circle placeholder.

Special rule: slicing `FruitWatermelon` gives `+1` life, up to 5 lives.

The background scales to the current Game view. The game works in Free Aspect, but a portrait aspect still matches the generated background best.

## Repository

Branch: `GD-6-novikov-one-button-game`

Gameplay video should be added separately after recording from Unity Play Mode.
