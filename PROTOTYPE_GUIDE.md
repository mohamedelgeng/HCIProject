# Gate Agent Prototype Guide

## How to run

1. Open this folder in Unity Editor **6000.6.3f1**.
2. Open `Assets/Scenes/BaselineGarden.unity` and press Play.
3. Use **WASD** to move Omar into the gate agent's interaction area.
4. Press **E** to speak. On a first visit, press **1** to introduce Omar.
5. Press **N** after the agent's response to start the next day.

## Compare the two prototypes

- **F1 — Version A (baseline):** the agent does not retain identity information, so it asks Omar to introduce himself on every visit. After he introduces himself, access is granted and the gate opens.
- **F2 — Version B (proposed memory behavior):** the agent accepts Omar's first introduction and opens the gate. It remembers him for later days, recognizes him on return, and opens the gate without asking him to repeat himself.

Changing versions resets the scenario to Day 1. The on-screen counter reports the day and how many times Omar has reintroduced himself during the current run. The AI is simulated locally; there is no backend or real AI service.

## Screen-recording sequence

Record both versions from the same starting state:

1. Show the controls and Version A label.
2. Approach the agent, interact, introduce Omar, and show the access-granted response and gate opening.
3. Press N, return to the agent, and show that Version A asks for an introduction again and increments the counter.
4. Press F2 and repeat the same two-day scenario. Show that Version B recognizes Omar on the return day and opens the gate without another introduction.
5. Keep the version label, dialogue, and counter visible in the recording.

## Unity source to share

Include `Assets`, `Packages`, and `ProjectSettings` in the Drive source folder, plus this guide. Unity-generated `Library`, `Temp`, and `Logs` folders are not needed. Keep the project version recorded in `ProjectSettings/ProjectVersion.txt` so recipients can open it with the matching Unity editor.

Before recording or submission, run the sequence above in Unity Play mode and fix any scene or Inspector errors. Record actual results in the report; do not treat this guide as evidence that the sequence has already been tested.
