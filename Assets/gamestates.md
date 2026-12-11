# Lighthouse Keeper

## List of Game States

| Name                | Values   | Description                                                       |
|---------------------|----------|-------------------------------------------------------------------|
| constant.false      | 0        | Is always set to 0                                                |
| constant.true       | 1        | Is always set to 1                                                |
| boat.hasArrived     | 0, 1     | Whether the boat has arrived at the lighthouse                    |
| boat.hasLeft        | 0, 1     | Whether the boat has left the lighthouse                          |
| boat.wasRemoved     | 0, 1     | Whether the boat was removed from the game                        |
| cottage.doorOpen    | 0, 1  | Whether the cottage door is open (0=Closed, 1=Open)               |
| generator.doorOpen  | 0, 1, 2  | Whether the generator door is open (0=Initial, 1=Open, 2=Closed)  |
| item.fuelKey        | 0, 1     | has the fuel key (0=No, 1=Yes)                                    |
| item.tools          | 0, 1     | has tools (0=No, 1=Yes)                                           |
| letter.wasRead      | 0, 1     | Whether the introduction letter was read                          |
| rain.isRaining      | 0, 1     | Whether it is raining                                             |
| rain.amount         | 0 to 100 | Amount of rain                                                    |
| storage.doorOpen    | 0, 1, 2  | Whether the storage door is locked (0=Locked, 1=Unlocked, 2=Open) |
| tide.level          | 0, 1     | Current tide level                                                |
| time.isDaytime      | 0, 1     | Whether it is daytime                                             |
| time.dayNumber      | 0, 1, 2  | Current day number (0=Day 1, 1=Day 2, 2=Day 3)                    |

## Power and light (published by `PowerPlant`, read-only)

The `PowerPlant` in `MANAGERS` runs the power simulation and writes these keys every frame (only changes fire events). Do not set them from anywhere else: change the simulation through its controls instead.

| Name                     | Values     | Description                                                                 |
|--------------------------|------------|-----------------------------------------------------------------------------|
| generator.state          | 0, 1, 2    | 0=Off, 1=Igniting, 2=Running                                                |
| generator.isRunning      | 0, 1       | The generator is running (it may still be idling with no power out)        |
| generator.output         | 0, 60, 100 | Output in percent. 60 = reduced output (a chamber needle is out of the green band) |
| fuel.level               | 0 to 100   | Day tank level in percent (40 L tank)                                       |
| power.mainBreaker        | 0, 1       | Generator-building breaker is on                                            |
| `breaker.<circuit>`      | 0, 1       | Switch position on the lighthouse board                                     |
| `power.<circuit>`        | 0, 1       | The circuit has power (generator running, main breaker on, switch on)       |
| rotation.motorBurnt      | 0, 1       | The lighthouse strike burnt the rotation motor; needs repair                |
| light.intensity          | 0, 1, 2    | Console setting: 0=Dark, 1=Low, 2=Full                                      |
| light.rotation           | 0, 1       | Console setting: 0=Sweep, 1=Hold                                            |
| light.heldSector         | 0 to 7     | Console setting: sector held in Hold mode (0=N, 1=NE, ... 7=NW)             |
| light.shutters           | 0 to 255   | Bit per sector (bit 0=N ... bit 7=NW), set when the shutter is open         |
| beam.isLit               | 0, 1       | The lamp is actually shining                                                |
| beam.intensity           | 0, 1, 2    | Effective intensity (0 when unpowered)                                      |
| beam.range               | metres     | 300 (Low) or 800 (Full), times the output (480 / 180 at reduced output)     |
| beam.isRotating          | 0, 1       | The rotation motor is turning (Sweep, powered, not burnt)                   |

`<circuit>` is one of `lamp`, `rotation`, `radio`, `lift`, `cottageLights`, `towerLights`.

Set once by `LightningStrikeInvokable`, so each scripted strike happens only once:

| Name                         | Values | Description                                  |
|------------------------------|--------|----------------------------------------------|
| lightning.struckLighthouse   | 0, 1   | The lighthouse strike (burns the rotation motor) has happened |
| lightning.struckGenerator    | 0, 1   | The generator-building strike (trips the main breaker) has happened |

## Usage

Canvas_WithPergament
  DependsOnState
    Action: DestroyWhenMet
    Check: Once
    Target: None
    Conditions:
      - Key: letter.wasRead
        Equal
        Value: 1

Canvas_WithPergament
  FadeIn:
    DependsOnState:
      Action: EnableWhenMet
      Check: Always
      Target: None
      Conditions:
        - Key: letter.wasRead
          Equal
          Value: 1
  Pergament:
    InputListener:
      Key: letter.wasRead
      Value: 1

Canvas_NoPergament
  DependsOnState
    Action: DestroyWhenMet
    Check: Once
    Target: None
    Conditions:
      - Key: letter.wasRead
        Equal
        Value: 0

BOAT_ARRIVAL
  DependsOnState
    Action: EnableWhenMet
    Check: Always
    Target: None
    Conditions:
      - Key: letter.wasRead
        Equal
        Value: 1

  Timeline
    DependsOnState
      Action: DisableWhenMet
      Check: Always
      Target: PLAYER
      Conditions:
        - Key: boat.hasArrived
          Equal
          Value: 0
    SetGameStateInvokable
      Key: boat.hasArrived
      Value: 1
    SetGameStateInvokable
      Key: boat.hasLeft
      Value: 1
    SetGameStateInvokable
      Key: boat.wasRemoved
      Value: 1
  OverridePlayerPosition
    DependsOnState
      Action: EnableWhenMet
      Check: Always
      Target:
      Conditions:
        - Key: boat.hasArrived
          Equal
          Value: 1

BOAT
  Character1
    InvokeWhenGameState
      Invokable: [link]
      Conditions
        - Key: boat.hasArrived
          Equal
          Value: 1
    SetAnimatorStateInvokable
      Animator: [link]
      Key: Rest1
      ParamterType: Trigger
    InvokeWhenGameState
      Invokable: [link]
      Conditions
        - Key: boat.hasLeft
          Equal
          Value: 1
    SetAnimatorStateInvokable
      Animator: [link]
      Key: Paddle
      ParamterType: Trigger
  CinemachineCamera
    DependsOnState
      Action: DisableWhenMet
      Check: Always
      Target: None
      Conditions:
        - Key: boat.hasArrived
          Equal
          Value: 1

Postion
  X0,97  0,04
  Y1,28  0,13
  Z0     0
Rottion
  X
  Y
  Z

Canas_WithPergament
  DpendsOnState
   Action: DestroyWhenMet
   Check: Once
   Target: None
   Conditions:
     - Key: letter.wasRead
       Equal
       Value: 1

Canas_WithPergament
  FdeIn:
   DependsOnState:
     Action: EnableWhenMet
     Check: Always
     Target: None
     Conditions:
       - Key: letter.wasRead
         Equal
         Value: 1
  Prgament:
   InputListener:
     Key: letter.wasRead
     Value: 1

Canas_NoPergament
  DpendsOnState
   Action: DestroyWhenMet
   Check: Once
   Target: None
   Conditions:
     - Key: letter.wasRead
       Equal
       Value: 0

BOA_ARRIVAL
  DpendsOnState
   Action: EnableWhenMet
   Check: Always
   Target: None
   Conditions:
     - Key: letter.wasRead
       Equal
       Value: 1

  Tmeline
   DependsOnState
     Action: DisableWhenMet
     Check: Always
     Target: PLAYER
     Conditions:
       - Key: boat.hasArrived
         Equal
         Value: 0
   SetGameStateInvokable
     Key: boat.hasArrived
     Value: 1
   SetGameStateInvokable
     Key: boat.hasLeft
     Value: 1
   SetGameStateInvokable
     Key: boat.wasRemoved
     Value: 1
  OerridePlayerPosition
   DependsOnState
     Action: EnableWhenMet
     Check: Always
     Target:
     Conditions:
       - Key: boat.hasArrived
         Equal
         Value: 1

BOA
  Caracter1
   InvokeWhenGameState
     Invokable: [link]
     Conditions
       - Key: boat.hasArrived
         Equal
         Value: 1
   SetAnimatorStateInvokable
     Animator: [link]
     Key: Rest1
     ParamterType: Trigger
   InvokeWhenGameState
     Invokable: [link]
     Conditions
       - Key: boat.hasLeft
         Equal
         Value: 1
   SetAnimatorStateInvokable
     Animator: [link]
     Key: Paddle
     ParamterType: Trigger
  CnemachineCamera
   DependsOnState
     Action: DisableWhenMet
     Check: Always
     Target: None
     Conditions:
       - Key: boat.hasArrived
         Equal
         Value: 1








