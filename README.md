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
| `lesson1-complete` | **Teacher answer branch:** `lesson1` with every Lesson 1 challenge done — start money $20, a −$10 `SpendButton` that flashes the money red when there is not enough, and a fence and flowers on the farm |

`main` always has the newest finished lesson. To start a lesson from where the last
one ended, check out the previous lesson's branch:

```bash
git clone https://github.com/advaspire12345/cluck-factory.git
cd cluck-factory
git checkout lesson1
```

Then open the folder in Unity Hub (**Add → Add project from disk**). The first open
takes a few minutes while Unity rebuilds its `Library` folder.

## Lesson 1 check

Open `Assets/Scenes/Farm.unity`, set the Game view to **Full HD (1920×1080)**, press
**Play** and click **+$1 (test)** five times. The label reads `$5`.

## Lesson 1 — all challenges complete (`lesson1-complete`)

`lesson1` plus the answers to every Lesson 1 challenge, for teachers to compare with:

| Challenge | What changed |
|---|---|
| 1 · Start rich | `GameManager` → **Money** = `20` in the Inspector, so the label reads `$20` from the start |
| 2 · Spend money | New `Assets/Scripts/UI/SpendButton.cs` on a **−$10** button (`SpendButton`), its On Click calls `SpendButton.Spend` — On Click only lists `void` methods, and `SpendMoney` returns a `bool` |
| 3 · Not enough money | `Spend` checks the `bool`; if it is `false` a coroutine turns **MoneyText** red for 0.5 s |
| Extra · Dress the farm | `FarmArea/Decor`: a fence (rail + 13 posts) and 8 flowers made from the Square and Circle sprites |

Check it: open `Farm.unity`, press **Play**, click **−$10** twice ($20 → $10 → $0), then once more:
nothing is taken and `$0` flashes red. Tested in Play mode with Unity 6000.6.10f1.

