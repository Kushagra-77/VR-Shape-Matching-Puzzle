# VR Shape Matching Puzzle

## Project Overview
VR Shape Matching Puzzle is a partially completed Virtual Reality application developed using Unity 6, C# and Meta XR SDK.

The project aims to allow users to grab three different shapes — Cube, Sphere and Cylinder — and place them into their corresponding sockets in a virtual environment.

## Technologies Used
- Unity 6
- C#
- Meta All-in-One SDK
- Oculus Interaction SDK
- OpenXR
- TextMeshPro

## Implemented Features
The following features have been developed or configured as part of the project:

- 3D room environment with a table and door.
- Three puzzle objects: Cube, Sphere and Cylinder.
- Rigidbody and Collider configurations.
- Hand Grab interaction setup.
- Snap Interactor and Snap Interactable configurations.
- Shape-specific socket filtering setup.
- Puzzle completion detection logic.
- Timer implementation.
- Completion UI and restart functionality.
- Door-opening animation.
- Object return behaviour.

**Note:** These features have not all been verified through runtime testing. Some functionality may require further development and debugging.

## Project Status
**Status: Partially Completed**

The project could not be fully completed within the available development time.

The following limitations affected development and testing:

1. Meta XR Simulator experienced initialization issues and repeatedly exited Play Mode when XR was initialized.
2. A physical Meta Quest headset was not available for testing.
3. Full VR interaction testing could therefore not be completed.
4. Some planned features remain incomplete or unverified.

As a result, the project should be considered a work in progress rather than a fully tested VR application.

## Setup Instructions
1. Clone or download this repository.
2. Open Unity Hub.
3. Select Add Project from Disk.
4. Choose the downloaded project folder.
5. Open the project using Unity 6.
6. Allow Unity to import the required packages.
7. Open the main scene located at `Assets/Scenes/VRPuzzleScene`.

## Build Instructions
1. Open File → Build Profiles.
2. Select the Meta Quest platform.
3. Ensure the main puzzle scene is included in the Scene List.
4. Configure the required Android and Meta XR settings.
5. Select Build to generate the APK.

## Future Improvements
- Complete and verify hand tracking and controller interactions.
- Test all grab and snap interactions on a physical Meta Quest headset.
- Complete incorrect-placement feedback.
- Verify timer, object return and puzzle completion behaviour.
- Implement remaining audio, haptic and wrist menu features.
- Improve animations and overall performance.
- Perform complete runtime testing and debugging.

## Developer
Kushagra Gupta

