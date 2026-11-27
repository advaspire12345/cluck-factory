# Cluck Factory — Unity 2D lesson project

An egg-farming idle game built one lesson at a time in **Unity 6 (6000.6.10f1)**,
Universal 2D template. Part of the **Unity · 2D Game Basis** course on
[learn.advaspire.io/unity](https://learn.advaspire.io/unity).

Chickens wander, eat, drink and lay eggs. Eggs ride a conveyor, the mouse works as a
magnet to pull them into a basket, and the money buys better chickens and machines.

## One branch per lesson

| Branch | What the project has at the end of that lesson |
|---|---|
| `lesson1` | Folders, camera (Viewport W 0.7), Farm and Collector zones, the Shop UI, `GameManager` money singleton and `MoneyUI`, a +$1 test button |
| `lesson2` | Real sprites (Pixels Per Unit 200) on every object, `ChickenWander` (walk, rest, turn), a `Chicken` prefab and five wandering chickens |

`main` always has the newest finished lesson. To start a lesson from where the last
one ended, check out the previous lesson's branch:

```bash
git clone https://github.com/advaspire12345/cluck-factory.git
cd cluck-factory
git checkout lesson2   # or lesson1
```

Then open the folder in Unity Hub (**Add → Add project from disk**). The first open
takes a few minutes while Unity rebuilds its `Library` folder.

## Lesson 1 check

Open `Assets/Scenes/Farm.unity`, set the Game view to **Full HD (1920×1080)**, press
**Play** and click **+$1 (test)** five times. The label reads `$5`.
