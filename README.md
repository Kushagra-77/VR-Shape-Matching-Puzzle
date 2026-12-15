# VR Shape Matching Puzzle

## Project Overview
VR Shape Matching Puzzle is a virtual reality application developed using Unity 6 and Meta XR SDK.

The objective is to pick up three different shapes — Cube, Sphere and Cylinder — and place each one into its corresponding socket.

## Technologies Used
- Unity 6
- C#
- Meta All-in-One SDK
- Oculus Interaction SDK
- TextMeshPro

## Implemented Features
- 3D VR room environment
- Three grabbable shapes: Cube, Sphere and Cylinder
- Hand Grab and Snap Interaction setup
- Shape-specific socket filtering
- Rigidbody and Collider configurations
- Puzzle completion detection
- Timer and restart functionality
- Socket color change on correct placement
- Door-opening animation
- Completion UI
- Object return behaviour

## Project Setup
1. Clone or download this repository.
2. Open Unity Hub.
3. Select Add Project from Disk.
4. Choose the downloaded project folder.
5. Open it using Unity 6.
6. Allow Unity to import the required packages.
7. Open the main puzzle scene from the Assets folder.

## Build Instructions
1. Open File → Build Profiles.
2. Select Android as the build platform.
3. Configure the required Meta XR and OpenXR settings.
4. Ensure the main puzzle scene is included in the build.
5. Build the project as an APK for a compatible Meta Quest device.

## Testing Limitations
The project has not been tested on a physical Meta Quest headset because a headset was unavailable. Full VR interaction and runtime behaviour therefore remain unverified.

## Developer
Kushagra Gupta
