# The Painter — a Slay the Spire 2 character mod

**The Painter** is a custom character for Slay the Spire 2, built with [BaseLib](https://github.com/Alchyr/BaseLib).
Channel ink into your Bonsai, ink Kanji onto the battlefield, and call spirits to fight beside you.

> Work in progress — cards, numbers and mechanics change often.

## Mechanics

- **Ink & Bonsai** — Ink grows your Bonsai through 6 stages, each unlocking new passive and active effects.
- **Kanji** — Four Kanji (山 Yama, 風 Kaze, 火 Hi, 月 Tsuki). Playing a Kanji card makes it active; playing another one triggers a combo.
- **Spirits** — Turtle, Tiger, Heron and Dragon spirits hold Ink and grant their own effects.
- **Kata** — A cycle of three movements: 序 Jo → 破 Ha → 急 Kyu. Many cards react to the current movement.

## Requirements

- Slay the Spire 2 (version 0.107.0 or later)
- [BaseLib](https://github.com/Alchyr/BaseLib) 3.4.8 or later

## Installation

1. Install BaseLib.
2. Download the latest release zip from the [Releases](../../releases) page.
3. Extract it so the files end up in `Slay the Spire 2/mods/Painter/`
   (it should contain `Painter.dll`, `Painter.pck` and `Painter.json`).
4. Launch the game and enable the mod.

## Building from source

1. Clone this repository.
2. Open the project in JetBrains Rider (or any .NET IDE).
3. Build the project; the build locates your Slay the Spire 2 install via `Sts2PathDiscovery.props`.
4. Export the Godot `.pck` and copy the output into your `mods/Painter` folder.

## Feedback

Bug reports and balance suggestions are welcome — open an [issue](../../issues).

## License

Code: MIT (see `LICENSE`). Slay the Spire 2 and its assets belong to Mega Crit.
