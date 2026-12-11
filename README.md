
# Bounce

## About the Project

This is my Games Middleware project, made using Unity. It was developed over four assignments, with each assignment adding new features to the game.

## Assignments

### Assignment 1: Custom Physics

Created a custom physics system with bouncing balls, sphere collisions and plane collisions.

### Assignment 2: Character Animation

Added the Elf character, animations, blend trees, animation events and IK.

### Assignment 3: Multiplayer

Added host and client networking using Unity Netcode. Players can spawn, throw, catch and interact with balls.

### Assignment 4: Emerging Technology

Added a local AI system using Ollama and Qwen2.5 VL 3B. The NPC Engie can look at screenshots of the game and describe what it sees using a speech bubble.

## Ball Controls

| Key | Action |
|---|---|
| Z | Spawn a ball |
| E | Pick up a ball |
| G | Throw a ball |
| F | Catch a ball |

The host spawns blue balls and the client spawns green balls. Each player can hold one ball at a time.

## Running the Project

1. Clone the repository.
2. Open Unity Hub.
3. Open the project using Unity 6000.5.1f1.
4. Open the `Assignment2and3` scene.
5. Press Play.

For multiplayer testing, run one instance as the host and another as the client.

## Running Assignment 4 AI

1. Install and open Ollama.
2. Download the Qwen2.5 VL 3B model using:

   ```bash
   ollama pull qwen2.5vl:3b
   ```

3. Make sure Ollama is running.
4. Open the Unity project and run the game.
5. Interact with Engie to see the AI responses.

## Technologies Used

Unity, C#, Unity Netcode, Animator, IK, Ollama and Qwen2.5 VL 3B.

## Author

Robert Smyth

Games Middleware Project
