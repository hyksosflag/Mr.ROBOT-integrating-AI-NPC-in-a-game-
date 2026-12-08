# Mr.ROBOT — integrating an AI NPC in a game

Mr.ROBOT is a third-person Unity platformer where you control a robot through obstacle courses, collect coins and stars, and talk to a non-player character (NPC) that answers you with a language model.

The NPC does not call a cloud service. It sends each question to a **local** OpenAI-compatible chat server running on your machine, so the conversation stays on your computer.

## Features

- Third-person robot controller (move, look, jump, sprint, crouch) built on the Unity Input System
- Collectibles (coins and stars) with a live counter
- Moving platforms, swinging axes, rotating and moving cube obstacles, and hinge joints
- Respawn when the robot falls below a height threshold, with a sound effect
- An NPC you can talk to: walk up to it, press **E**, type a question, and read the reply in the dialogue panel. Press **Esc** to close the dialogue.

## Requirements

- Unity **6000.3.10f1** (the version recorded in `ProjectSettings/ProjectVersion.txt`), installed through Unity Hub
- Universal Render Pipeline and Input System (both are listed in `Packages/manifest.json` and are installed automatically)
- A local LLM server that exposes an OpenAI-compatible endpoint at `http://localhost:5001/v1/chat/completions`. Any server that does this will work, for example llama.cpp's server or LM Studio, set to listen on port 5001.

## Getting started

1. Clone the repository:
   ```bash
   git clone https://github.com/hyksosflag/Mr.ROBOT-integrating-AI-NPC-in-a-game-.git
   ```
2. In Unity Hub, click **Add** and choose the cloned folder. Open it with Unity 6000.3.10f1.
3. Unity creates the `Library/` folder on first open. It is not stored in the repository, so the first import takes a few minutes.
4. Open `Assets/Scenes/SampleScene.unity` and press Play.

## Running the NPC

1. Start your local LLM server on port **5001** before you press Play. The NPC expects a model named `local-model`.
2. In the game, walk to the NPC. The interaction prompt appears.
3. Press **E** to open the dialogue panel, type your message, and send it.
4. The NPC replies in French with a short answer (the request limits the reply to 40 tokens). Its system prompt is: *"Tu es un NPC. Réponds brièvement en français."*

If the server is not running, the dialogue panel shows `Erreur API` with the error message, and the Unity console logs the details.

## Project structure

```
Assets/
  Scripts/                 Gameplay scripts used by the scene
    NPCinteractions.cs     NPC dialogue: proximity trigger, UI, and HTTP call to the local LLM
    HingeAnchorLinker.cs   Sets hinge joint anchors from a child transform
    MovingCube.cs, MovingX.cs, Rotator.cs, Swing.cs   Obstacle motion
  SourceFiles/
    Scripts/               Player and pickup scripts (ThirdPersonController, RespawnPlayer, Pickup,
                           UpdateCollectibleCount, MotionAudioController)
    InputSystem/           Input actions and their C# wrapper
    StarterAssets/         Third-person controller assets
    TimmyRobot/            Robot models, textures, materials and sound
  Prefabs/                 Coin, Axe, Moving_Platform, Cube-obstacle, PlayerRobot
  Scenes/SampleScene.unity The playable level
Packages/                  Unity package manifest and lock file
ProjectSettings/           Unity project settings
```

## How the NPC works

`NPCinteractions.cs` does four things:

1. **Proximity:** a trigger collider around the NPC detects the player and shows the interaction prompt.
2. **Dialogue UI:** pressing **E** shows the dialogue panel, releases the cursor, and disables player movement. Pressing **Esc** closes the panel and restores them. Leaving the trigger also hides the panel.
3. **Request:** the player's message is lowercased and trimmed, then sent as JSON to the local endpoint with `UnityWebRequest`.
4. **Reply:** the first choice in the response is shown in the NPC's text field. A malformed response shows `probléme de format.`

The request body and the response classes are defined inside the script.

## Notes

- The script's endpoint, model name and token limit are hard-coded fields (`apiUrl`, `model`, `max_tokens`). Change them in the script to use a different server.
- `Assets/_Recovery/` holds scene backups (`0.unity` and two copies). The game runs from `SampleScene.unity`.
