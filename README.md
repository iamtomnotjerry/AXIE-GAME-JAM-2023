# Axie Game Jam 2023

2D action game prototype built in **Unity (C#)** during the official **Sky Mavis Axie Game Jam 2023** (October 2023) as a team submission using Git feature branches and pull requests.

## Technical Highlights & Contributions

- **Player & Weapon Combat (Assets/Prefabs/playerPrefabs/Player.cs, Assets/Scripts/Player/PlayerAttackBow.cs):** Implemented player combat controls, bow & arrow projectiles (long_bow.prefab, stone_arrow.prefab), and sword damage scaling on level-up.
- **Enemy & Boss Systems (Assets/Scripts/Enemy/Enemy_Stats.cs, Assets/Scripts/Boss/Boss.cs):** Built enemy/boss combat stat handling, collision damage logic, and death VFX triggers using Unity prefabs.
- **UI & Scene Flow (Assets/Scenes/Menu.unity, Assets/Scenes/Instruction.unity, Assets/Scripts/Menu/ClickButton.cs):** Set up main menu, in-game instruction scenes, and UGUI button navigation.
- **Team Workflow:** Collaborated across feature branches (eature-boss, eature-cn, eature-game-end) with pull requests and rapid game-jam bug fixing.

## Stack

- **Engine:** Unity 2D (Prefabs, UGUI, TextMesh Pro, Spine 2D assets)
- **Language:** C#
- **Version Control:** Git / GitHub (feature-branch PR workflow)

## Opening Locally

1. Clone this repository.
2. Open the root folder in **Unity Hub** using a compatible Unity 2022 LTS / Unity 2D editor version.
3. Load Assets/Scenes/Menu.unity and press **Play**.