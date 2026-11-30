# A3 - Superhot VR: Castle Robots

This is my Assessment 3 for VR/AR and Spatial Computing. It's a VR game for Meta Quest 2 made in Unity 6. I took my A2 Superhot prototype ([A2-Superhot](https://github.com/umed-khasanov/A2-Superhot)) and made it into a small game with a castle, robot enemies and a boss.

Gameplay video: (add link here)

## What the game is about

You stand in front of a small castle. Robot drones fly around you and shoot slow bullets. You have to kill them with your fists or by throwing stuff at them, and you have to dodge the bullets.

1. Punch the green START button to begin.
2. Level 1: kill all 5 drones (1 hit each).
3. The gates open and the boss drone wakes up. It needs 5 hits and shoots 3 bullets at once.
4. Kill the boss and walk out of the exit gate to win.

I have 3 HP. If I die the level restarts. Bullets are slow on purpose, so you can dodge them or punch them away. When a drone dies it turns off and falls on the ground. You can also pick up rocks and wheels and throw them at drones.

## Controls (Quest 2)

- Move: thumbstick
- Punch: swing the controller fast
- Grab / throw: grip button
- Start: punch the START button (in the simulator press Space)

## What I made

- Drone enemy script (flies around the player, shoots, can be hit and falls down)
- Bullet script (hits the player, or gets punched away)
- Level manager (kill drones -> gates open -> boss -> win)
- Player health and HUD
- START button and a speed setting to make the game slower or faster
- Sounds and music (shooting, breaking, getting hit, button, background music)
- Castle and level built by hand in Unity from Kenney pieces

## How to run

1. Open the project in Unity Hub with Unity 6000.3.22f1.
2. Open the scene `Assets/A3/Scenes/town.unity`.
3. Press Play (Meta XR Simulator) or Build and Run to Quest 2.

Needs: XR Interaction Toolkit 3.3.2, XR Hands 1.9.0, OpenXR 1.18.0.


## Youtube Gameplay video
https://youtu.be/wWTxlVSkVMg


## Credits

3D models:
- Castle Kit - Kenney (CC0)
- Fantasy Town Kit - Kenney (CC0)
- Sci-Fi Essentials Kit (robot) - Quaternius (CC0)
- Rocks - (add source)

Sounds and music (all from Pixabay, https://pixabay.com/sound-effects/, Pixabay Content License):
- shoot - Pixabay
- break - Pixabay
- clank - Pixabay
- hurt - Pixabay
- click - Pixabay
- start - Pixabay
- music - Pixabay

## Author

Umedchon Khasanov (K00322179), TUS Midwest