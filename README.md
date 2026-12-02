# Inner Fight – Enemy Waves with Object Pooling

**Studio 3 – Research and Demo 2**

**By:** Nourhan Amr El Shorbagy

## Overview

For this demo, I worked on the enemy spawning system for Inner Fight. My goal was to create an arena where enemies appear in waves, warn the player before spawning, and reuse enemies instead of repeatedly creating and destroying them.

## Technical Research

### What is object pooling?

Object pooling is a technique that allows existing game objects to be reused. Instead of destroying an enemy when it is defeated, it can be deactivated and returned to a pool. When another enemy is needed, the system can activate an existing one.

This is useful for Inner Fight because enemies spawn repeatedly throughout the arena.

### How does Unity's ObjectPool work?

Unity provides an ObjectPool class that manages reusable objects through functions such as Get() and Release(). Get retrieves an available object, while Release returns it to the pool.

For my demo, I used a custom EnemyPool script to manage enemy reuse and track how many enemies were created and reused.

### How should an enemy be reset?

Before reusing an enemy, its position and relevant gameplay states should be reset. In the final game, this should also include health, movement, attack states and timers.

### How are waves connected?

The WaveManager controls the order of the waves. Each wave must be cleared before the next one begins. This prevents different waves from overlapping unintentionally.

### Alternative spawning technique

An alternative is using Instantiate() and Destroy() whenever an enemy spawns or is defeated.

This approach is simpler to implement, but repeatedly creating and destroying enemies can introduce additional runtime overhead. Object pooling is more suitable for our arena because enemies are spawned frequently.

## Connecting the Research to Inner Fight

### Spawn warning

I implemented a warning shadow that appears on the arena floor three seconds before an enemy spawns. This gives the player time to react and makes enemy spawning more predictable.

### Wave checkpoints

Each wave acts as a checkpoint. The restart system allows the current wave to be restarted instead of making the player repeat the entire arena.

### Separate enemy pools

I used separate pools for the slow walker and lunger enemies. This makes it easier to manage their different prefabs and eventually their different movement and attack behaviors.

## Implementation

The two main scripts are:

- **EnemyPool.cs:** Handles enemy creation, activation and reuse.
- **WaveManager.cs:** Controls wave progression, spawn warnings and restarting the current wave.

The wave configuration can be adjusted through the Unity Inspector.

| Wave | Walkers | Lungers | Total |
|---|---:|---:|---:|
| Wave 1 | 3 | 0 | 3 |
| Wave 2 | 3 | 2 | 5 |
| Wave 3 | 4 | 3 | 7 |
| Total | 10 | 5 | 15 |

Warning duration: 3 seconds.

Time between waves: 2 seconds.

## Testing and Results

I tested the demo by running all three waves in Unity and observing the enemy creation and reuse messages in the Console.

| Measurement | Result |
|---|---:|
| Total enemy spawns | 15 |
| New enemy instances created | 7 |
| Enemy instances reused | 8 |
| Reduction in new enemy creations | 53.3% |

The results show that the pool successfully reused enemies across waves. All three waves were completed successfully.

The reduction refers to the number of enemy instances created, rather than measured frame-rate or memory improvements.

## Demo Screenshots

### Spawn warning
<img width="618" height="615" alt="Screenshot 2026-12-03 at 1 13 41 AM" src="https://github.com/user-attachments/assets/6f0d1c45-bf6c-4014-a971-b7345eb26da9" />
### Active enemy wave
<img width="798" height="792" alt="Screenshot 2026-12-03 at 1 14 12 AM" src="https://github.com/user-attachments/assets/c5285eba-909a-402e-beea-a6e4437e2692" />
### Wave checkpoint and restart
<img width="620" height="611" alt="Screenshot 2026-12-03 at 1 14 50 AM" src="https://github.com/user-attachments/assets/53d8756d-7fdb-4996-912b-466a76996c85" />
### Console results and wave completion
<img width="578" height="502" alt="Screenshot 2026-12-03 at 1 15 33 AM" src="https://github.com/user-attachments/assets/415bce10-5738-4737-8af7-48dc46cc7ed3" />

## How to Run the Demo

1. Open the project in Unity.
2. Navigate to Assets/Nourhan_WaveDemo.
3. Open the demo scene.
4. Enter Play Mode.
5. Observe the spawn warnings and enemy waves.
6. Clear the enemies to progress through the waves.
7. Test the restart system and check the Console for pooling results.

## Next Step

I would like to compare the custom pooling system with Unity's built-in ObjectPool class using the same wave configuration.

I would also use the Unity Profiler to compare object creation, garbage collection and frame performance.

**Question for the team's How do I list:**

How do we integrate reusable enemy pools into the main arena while correctly resetting each enemy's health, movement and attack behavior?

## References

- Unity Documentation – ObjectPool: https://docs.unity3d.com/ScriptReference/Pool.ObjectPool_1.html
- Unity Documentation – GameObject.SetActive: https://docs.unity3d.com/ScriptReference/GameObject.SetActive.html
- Unity Documentation – Coroutines: https://docs.unity3d.com/Manual/Coroutines.html
- Unity Documentation – WaitForSeconds: https://docs.unity3d.com/ScriptReference/WaitForSeconds.html

## AI Usage

I used ChatGPT to assist with understanding,explaining  object pooling, implementation guidance, debugging and organizing the documentation. I tested the demo in Unity.
