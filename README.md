# Treasure Hunt

A small game: 9 chests, one of them is winning, 3 attempts to find it. A win gives coins or gems.

## How to run & build

Requires Unity 6000.5.4f1 and Git.

- **Start**: Open the project, select the scene Game.unity and press Play
- **Build**: Default building pipeline for Win, already set up
- **Tests**: Unity Test Runner, EditMode: `Window > General > Test Runner > EditMode > Run All`
- **Configs**: count of chests, attempts, time to open and rewards are in `Assets/TreasureHunt/Content/Configs/GameConfig.asset`

## Architecture

Code split in two assemblies:

- **Core** - rules. Building without reference to Unity (one dependencie it's UniTask)
- **Game** - everything what needs Unity: boot, views, assets (configs), saves etc.

| Layer           | What doing                                                                     | What don't know                        |
|-----------------|--------------------------------------------------------------------------------|----------------------------------------|
| `GameBootstrap` | Entry Point. Validate data, creates everything downward and links              | Rules                                  |
| `*System`       | Glue. Listens controllers and views, transport calls beetwen them              | Models and concrete views              |
| `*Controller`   | Rules. Changing own's model and by events tells what happens                   | Unity, views, other controllers upward |
| `*Model`        | Raw data. Round state and wallet are internal, configs are public but readonly | Everything other                       |
| `*View`         | Shows what asked and tells about input                                         | Controllers and rules                  |

Who controls whom, from top to bottom. Blue - Core, green - Game. `IWalletStorage` itself is defined in Core but implemented in Game.

```mermaid
flowchart TD
    Boot[GameBootstrap]
    Boot -->|"loads configs"| Provider["IConfigProvider<br/>(AssetConfigProvider)"]
    Boot -->|"creates and runs"| Flow[GameFlowSystem]

    Flow -->|"start round, select a chest<br/>events: chest state, attempts, win, lose"| Round[RoundController]
    Flow -->|"roll reward"| Rewards[RewardController]
    Flow -->|"grant reward<br/>events: balance was changed"| Wallet[WalletController]
    Flow -->|"what shows<br/>events: start pressed, chest pressed"| Screen["IGameScreenView<br/>(GameScreenView)"]

    Round --> RoundModel
    Wallet --> WalletModel
    Wallet -->|"load, save"| Storage["IWalletStorage<br/>(JsonWalletStorage)"]

    Screen --> Board[ChestBoardView] --> Chest[ChestView]
    Screen --> Counters[RewardCountersView] --> Counter[RewardCounterView]

    classDef core fill:#dbe9ff,stroke:#3b6fc4,color:#10233f
    classDef unity fill:#dff5e3,stroke:#3c9a55,color:#10331b
    class Round,Rewards,Wallet,RoundModel,WalletModel core
    class Boot,Provider,Flow,Storage,Screen,Board,Chest,Counters,Counter unity
```

One click on a chest from begin to end:

1. `ChestView` tells about a click, `GameFlowSystem` sends the chest number to `RoundController`
2. `RoundController` closes the previous chest, if it's opening right now, and cancels its await. No attempt is spent
3. New chest transits to `Opening` state and controller waits `T` seconds
4. When the await is finished, the controller decides whether the chest wins or is empty (the last empty one means a loss) and raises events
5. When Win `GameFlowSystem` asks for a reward from `RewardController`, send it to `WalletController` and shows a result

### Why separate this way

- **Cancel can be tested without a real delay.** The delay is passed into `RoundController` from outside. In tests it is replaced with `ManualDelay` and the test decides when the opening is finished.
- **Rules don't depend on the engine or on views.** The compiler watches the first: `Core` doesn't have references to Unity. View only draws and tells about input. So layout for phones (`5998a02`) didn't affect anything except views and the scene.
- **The whole flow can be tested without scene**. `GameFlowSystem` managing view through `IGameScreenView`, so tests uses a fake class.
- **New reward type doesn't require new code.** Create a `RewardDefinitionAsset`, add it to the reward catalog and to `Reward Drops` in `GameConfig`. Without the second step it never drops.
- **Config can come from a server.** Implement another `IConfigProvider` and change one line in `GameBootstrap`. Validation stays the same.
- **Bad data shows up at load, not in the middle of a round.** An invalid catalog or config stops the game before the Start button becomes available. A damaged save doesn't stop it: the player sees a message and starts from zero. If progress can't be saved, the player sees a message too.

### Trade-offs

- **There are more layers than 9 chests need.** I made the project with growth in mind, so rules and flows can be tested. Cost: to follow one click you have to open several files. For a PROTOTYPE I would leave only a single assembly and read configs right from the asset.
- **Json instead of `PlayerPrefs`.** PlayerPrefs don't report a failed save, but writing a file does. Cost: the balance is easy to edit. In a real game it would be encrypted or saved remotely.
- **A corrupted save starts from zero.** The player sees the message, but there is no backup. It is worth adding in production, not in a test task.
- **Data is checked only at boot.** The rest of the code doesn't need null-checks. Cost: one mistake in the configs and the game won't run.

### How I use AI

I work with Claude Code. First we argue about the architecture, and only after that it starts to write the code.

- **What AI wrote:** code, tests, scenes, temp art and a draft of README.
- **What I decided and changed:** layers and rules for them; kind of reward separate from balance; controllers are linked by one system; counters and the board live in their own views. I reviewed the code several times and chose what to change or fix, and how. Another AI run, which knows nothing about the previous one, looked for errors together with me.

Mistakes it made (both are fixed):
- **A win could be lost.** The code raised the chest event before the win event, so an exception while drawing chests could leave the player without a reward. AI advised to keep it, I insisted. Now the win event goes first.
- **The save system couldn't report a failed save.** AI wanted to keep the balance in `PlayerPrefs` and return `false` if saving failed. But `PlayerPrefs.Save()` returns nothing, so the player would never see "Progress not saved". I moved the save system to a Json file.
