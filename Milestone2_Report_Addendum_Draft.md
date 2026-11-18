# Milestone 2 â€” Prototyping

> **Draft for insertion into the Milestone 1 report.** The Milestone 1 report was not present in the Unity project when this draft was prepared. Merge this section into that report, retain its original requirements and design decisions, and replace every bracketed field before submission.

## Project and team

- **Project title:** [Use the title from the Milestone 1 report]
- **Course:** INCS 512 â€” Human Computer Interaction, Winter 2026
- **Team:** [Add all team members]
- **Prototype:** AI-assisted gate access and resident recognition
- **Unity version:** 6000.6.3f1
- **Report update date:** 10 November 2026

## 1. Milestone 2 requirements

The assignment brief requires two Unity prototype versions, a high-fidelity interactive experience with a final UI look and simulated backend behavior, and a Drive folder containing the Unity source, a screen recording of both versions, and this report added to the Milestone 1 report. Real AI or backend implementation is not required; simulated behaviors are acceptable. Version A represents the baseline without the proposed solution. Version B represents the proposed design agreed in Milestone 1.

### Requirements mapped to this prototype

| Requirement | Prototype interpretation | Evidence to include |
|---|---|---|
| Version A baseline | The gate agent has no persistent memory and asks Omar to identify himself on each visit. | Screenshot/video of first and return visits; repeat counter. |
| Version B proposed solution | The gate agent remembers Omar after an initial introduction and recognizes him on a later visit. | Screenshot/video of first visit and recognized return visit. |
| Simulated AI/backend | Local scripted state simulates recognition; no network or AI service is used. | Source code and the same scenario recorded in both versions. |
| High-fidelity UI and design systems | Present the A and B visual language from the Milestone 1 designs and show the interaction in the Unity scene. | Insert approved screens/mockups and final in-scene screenshots. **Confirm this matches the agreed Milestone 1 design.** |
| Unity source | Share the Unity project, including both versions. | Drive link and project folder contents. |
| Screen recording | Record a complete run of A and B from equivalent starting states. | MP4 link. |
| Journey report | Add requirements, methods, and results to the original report. | This addendum merged into the Milestone 1 report. |

## 2. Design intent and scenario

The prototype explores how a gate agent's memory of a returning resident affects access and the need to repeat identity information. The comparison uses the same resident, gate, agent, and two-day scenario in both versions. The manipulated condition is whether the agent retains the resident's identity between days.

**Confirm against Milestone 1:** [Replace or refine this paragraph using the exact problem statement, user needs, proposed solution, and design decisions agreed in Milestone 1. Do not submit this inferred summary if it differs from the team's prior work.]

## 3. Prototype versions

### Version A â€” Baseline without memory

The agent begins each day without recognizing Omar. Omar approaches, presses **E**, and is asked to identify himself. Pressing **1** simulates giving his introduction. The agent grants access and opens the gate, but does not retain Omar's identity. On the following day the agent asks him to introduce himself again. A visible counter tracks repeat introductions. The simulation advances to another day with **N** so the repeated baseline interaction can be demonstrated.

### Version B â€” Proposed memory behavior

The first visit follows the same introduction flow. The prototype stores a local in-session flag, accepts the introduction, and opens the gate. On a later day, the agent recognizes Omar and opens the gate without asking him to repeat his introduction. The same counter makes the change in repeated effort visible.

Both versions are controlled in one Unity scene: **F1** selects A and **F2** selects B. Selecting a version resets the scenario to Day 1. **WASD** moves Omar, **E** starts interaction, **1** introduces him, and **N** advances after the visit is complete. Recognition is scripted; this is not a deployed AI or backend.

## 4. Methods and implementation journey

The project uses Unity 6000.6.3f1 and a single scene, `Assets/Scenes/BaselineGarden.unity`. The scene contains the Omar player, an agent interaction trigger, a gate, and a UI manager. The scripts divide the interaction into movement (`OmarMovement`), proximity dialogue (`GAteAgentDialogue`), session/day and memory state (`GameManager`), gate animation (`GateController`), and on-screen dialogue/status (`UIManager`).

The prototype journey for this milestone is:

1. Translate the Milestone 1 concept into the repeated-identity gate scenario. [Link to the original requirement or design artifact.]
2. Keep the baseline and proposed conditions in one scene, with a direct version switch.
3. Add a simulated memory state so the A/B difference can be demonstrated without a backend.
4. Add day progression, gate feedback, and a repeat-introduction counter so the experience can be compared.
5. Run the same scenario in both versions, capture evidence, and use observations to refine the UI and flow. **This step remains to be completed and documented with actual observations.**

### Scenario procedure for comparable evidence

For each version, begin from Day 1 and follow the same steps:

1. Move Omar to the agent, press **E**, and introduce him with **1**.
2. Confirm the on-screen response and record that the gate opens after introduction in both versions.
3. Press **N** to start Day 2 and approach the agent again.
4. Record whether the agent requests another introduction, whether the gate opens, and the counter value.

## 5. Results and current status

### Implementation status from source inspection

The Unity project contains a configured `BaselineGarden` scene and the scripts listed above. The A/B interaction logic has been connected in source: Version A does not recognize a return visit; Version B recognizes Omar after his first introduction; both conditions have day progression and a repeat-introduction counter. Version selection is shown in the on-screen status panel.

**These are implementation facts from code inspection, not play-test results. The updated scripts have not yet been run through the scenario in Unity in this report.** Complete the table below after a Play mode run and correct any discrepancies before claiming the behavior works.

| Check | Version A observed result | Version B observed result | Pass/issues |
|---|---|---|---|
| First interaction asks Omar to introduce himself | [Expected: yes] | [Expected: yes] | [Fill after run] |
| After first introduction | [Expected: accepted; gate opens] | [Expected: accepted; gate opens] | [Fill after run] |
| Day advances with N | [Fill after run] | [Fill after run] | [Fill] |
| Return interaction recognizes Omar | [Expected: no] | [Expected: yes] | [Fill after run] |
| Return interaction requires another introduction | [Expected: yes] | [Expected: no] | [Fill after run] |
| Return access outcome | [Expected: accepted after reintroduction; gate opens] | [Expected: recognized without reintroduction; gate opens] | [Fill after run] |
| Repeat counter reflects the run | [Fill after run] | [Fill after run] | [Fill] |

### User evaluation

No user evaluation results are included in this draft. If the team conducts a walkthrough or usability test, record the number and type of participants, tasks, observations, issues, and design changes. Do not present a developer walkthrough as a user study.

## 6. Remaining work before final submission

- Compare the visual UI in A and B with the design systems approved in Milestone 1; add the agreed final screens and visual details. The current on-screen panel is functional but should not be described as high fidelity until visually reviewed against those designs.
- Run and document the A/B scenario in Unity Play mode; resolve scene, Inspector, and console issues.
- Capture screenshots from both versions and insert them here with captions.
- Record and review a complete screen recording showing both versions from equivalent starting states.
- Include the Unity source project (`Assets`, `Packages`, and `ProjectSettings`) in the Drive folder. Add a README with controls and Unity version; generated `Library`, `Temp`, and `Logs` folders are not necessary.
- Add the Drive folder link and video link below, then verify the instructor can access them.
- Merge this addendum into the original Milestone 1 report and remove this draft notice and all bracketed placeholders.

## 7. Submission links and evidence

- **Drive folder:** [Add shared link and confirm access]
- **Unity source location within Drive:** [Add path]
- **A/B screen recording:** [Add video link]
- **Version A screenshot(s):** [Insert]
- **Version B screenshot(s):** [Insert]
- **Unity Play mode checks completed by / date:** [Add names and date]

## 8. Limitations

The memory behavior is a local scripted simulation, as permitted by the assignment brief. It does not use a real AI model, database, identity service, or persistent storage across application launches. The repetition counter is a prototype measure of repeated introductions, not a validated user outcome. Visual fidelity and observed behavior must be reviewed in Unity against the Milestone 1 design before this report is treated as final.

