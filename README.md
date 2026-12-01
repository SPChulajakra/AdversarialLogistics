# Adversarial Logistics

A Unity sandbox simulator for automated parcel-sorting conveyors. The user places belts, junctions and spawners on a grid at runtime, and a reinforcement-learning agent (PPO, Unity ML-Agents) learns to control a diverter that routes red and blue parcels into the correct drop zone. A dynamic-difficulty spawner can speed up or slow down parcel arrival based on the agent's current accuracy to stress-test it.

Graduation project, Computer and Artificial Intelligence Engineering, Panyapiwat Institute of Management (PIM), 2026. Thesis title: *Customizable Automated Parcel Sorting Conveyor Simulator Using Machine Learning Technology*.

![Demo](docs/demo.png)

## Features

- **Runtime layout editing:** grid snapping, 45/90 degree rotation, automatic input/output node connection between belt pieces, and a delete (bulldozer) mode.
- **Three parcel types:** red (40%), blue (40%) and malformed black parcels (20%).
- **Learning agent:** a diverter with three actions (center, swing left 45 degrees, swing right 45 degrees) trained with PPO.
- **Exception handling:** malformed parcels are caught by an incinerator. This runs separately from the agent's policy, so it is reported as its own metric.
- **Dynamic difficulty (DDA) spawner:** switchable in the Inspector (`Adversarial Mode`). When on, the spawn interval depends on accuracy: 1.2 s at 85% or above, 4.0 s below 70%, 2.5 s otherwise. When off, parcels arrive at a fixed interval.
- **Live dashboard and telemetry:** total spawned, correct, incorrect, exceptions cleared and accuracy on screen, plus a CSV log written every 2 seconds.

## Agent design

| Part | Detail |
|---|---|
| Algorithm | PPO via Unity ML-Agents (`mlagents-learn`), 3,000,000 training steps |
| Observations | Ray Perception Sensor 3D (7 rays, 90 degree field of view, 10 m range, detects RedBox / BlueBox / BlackBox tags) plus the diverter's current angle |
| Actions | One discrete branch with 3 choices: center, swing left 45 deg, swing right 45 deg |
| Rewards | +1.0 correct drop, -1.0 wrong drop or a good parcel falling off the belt, -0.001 per decision step |
| Diverter | Swing angle 45 deg, swing speed 10; a decision is requested every 10 steps; 2,000 steps per episode |
| Manual control | Heuristic mode with the Left / Right arrow keys |

Reward hacking case study: early training runs learned to hold the diverter in one position, because the per-step time penalty made standing still look profitable while one parcel type still got sorted correctly. The thesis documents this as a specification-gaming example and proposes reward shaping as the fix. The current reward function does not yet cover every such local optimum.

## Results (from the thesis)

**Controlled load test.** Fixed spawn interval, DDA switched off, same layout and the same trained model, 3 runs of 5 minutes per condition (9 runs in total).

| Condition | Spawn interval | Parcels (avg) | Accuracy (avg) | Accuracy (min - max) | Throughput (parcels/min) | Effective throughput (correct/min) |
|---|---|---|---|---|---|---|
| A, low load | 4.0 s | 78.00 | 99.37% | 98.11 - 100.0% | 15.60 | 11.53 |
| B, normal load | 2.5 s | 123.33 | 97.77% | 96.39 - 98.91% | 24.67 | 17.93 |
| C, high load | 1.2 s | 255.33 | 88.43% | 87.24 - 90.73% | 51.07 | 35.27 |

Accuracy degradation from low to high load is 10.94 percentage points. The main cause identified is the diverter's fixed swing response time: when parcels arrive faster than it can return to its ready position, sorting errors and collisions pile up.

**Continuous DDA run.** One 1,426.79 s (about 23.7 min) run with the dynamic-difficulty spawner on.

| Spawned | Correct | Incorrect | Malformed cleared | Accuracy |
|---|---|---|---|---|
| 1,044 | 715 | 113 | 206 | 86.35% |

Accuracy = correct / (correct + incorrect). Ten parcels were still on the belt when logging stopped, so they are not counted in any group.

## Controls

| Input | Action |
|---|---|
| Left click | Place the selected piece / remove a piece in delete mode |
| Right click | Cancel placement |
| `R` / `Shift + R` | Rotate clockwise / counter-clockwise (45 deg for straight belts, 90 deg for others) |
| `W A S D` | Move the camera |
| Mouse wheel | Zoom |

<!-- TODO: add how to pick a piece to place (UI buttons?) and how to toggle delete mode -->

## Requirements and how to run

- Unity **2022.3.62f3**
- Packages are in `Packages/manifest.json` (ML-Agents 2.0.2, TextMeshPro) and install automatically on first open.
- Training only: Python 3.9 with PyTorch and the `mlagents` package. <!-- TODO: add the exact mlagents Python package version and where the training YAML config is -->

1. Clone the repo and open the folder with Unity Hub.
2. Open `Assets/Scenes/SampleScene.unity`.
3. Press Play. The agent runs in Inference Only mode with the included trained model.

The trained model is included as `Assets/Model/SorterBrain 2.onnx`. To reproduce the controlled load test, untick `Adversarial Mode` on the Spawner and set `Fixed Spawn Interval` to 4.0, 2.5 or 1.2.

## Project structure

```
Assets/
  Scripts/     Gameplay and agent code (C#)
  Prefabs/     Belts, junctions, spawner, incinerator, parcels
  Model/       Trained agent (SorterBrain 2.onnx)
  Scenes/      SampleScene
  Materials/
Packages/      Package manifest
ProjectSettings/
```

Main scripts: `SorterAgent` (ML-Agents agent), `BoxSpawner` (spawning and DDA), `PlacementManager` (building and deleting), `ScoreManager` (stats and UI), `TelemetryLogger` (CSV log), `DropZone`, `KillZoneLogic`, `IncineratorLogic`, `RTSCameraController`.

## Limitations

- No quantitative comparison against a rule-based baseline; the thesis only compares them qualitatively.
- Under DDA the diverter's physical response time is the bottleneck: accuracy drops when the spawner speeds up suddenly, and the swing can knock parcels off the belt.
- The reward function does not yet prevent every local-optimum behaviour.
- No user testing of the layout editor, and the UI is a functional prototype.
- Single scene, trained and tested in simulation only (sim-to-real gap not addressed).
- Code comments are partly in Thai.

## Author and AI assistance

Chulajakra Suphapphet, final-year student at PIM. As disclosed in the thesis, AI tools (Claude and Google Gemini) helped with parts of the code, data formatting and documentation; the research design, system architecture, experiments and verification of results were done by the author.
