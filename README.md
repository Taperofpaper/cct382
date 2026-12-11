**Mechanics**

- Melt Ice by left clicking -- your fire beam will activate
![](Readme%20Resources/melt.gif)
- Patrolling Enemy AI -- moves between pre-determined waypoints using a Finite State Machine
![](Readme%20Resources/enemy_patrol.gif)
- Hitpoints System / Damage -- Track your healthbar to ensure the enemy doesn't kill you
![](Readme%20Resources/damage.gif)
  
**Architecture Summary**
- Enemy AI -- A Finite State Machine (FSM) controls and manages the current state of the enemy. The relevant states are: Patrol, Chase, Attack
- Unity NavMesh -- Used alongside enemy AI so the capsule can navigate the 3D envrionment
- New Input System -- Used to add a layer of abstraction between player input hardware and the in-game consequence
- Global Volume -- Added a red tint bloom effect 
- Raycasting/Unity.Raycast -- Used with both Enemy AI (for player detection) and the Hero Mechanic (melting ice)
- CharacterController -- Provides a high-level interface for managing player movement and mapping it with the correct animations.
- Cinemachine -- Allows for 3rd person views and camera controls, as well as fixing the crosshair to the mouse position.

**How to Run the Build**
Navigate to folder A1, A2, or A3 (use A3 for the latest build) -- Download the .zip file, extract it, then run the associated Unity .exe

**External libraries / Assets used:**

Undertale Hurt Sound by Toby Fox 

Low Poly Tree Pack by BROKEN VECTOR 

Treasure Chest - PBR by THOMAS K. KERFF

Basic Human Motions FREE by Kevin Iglesias
