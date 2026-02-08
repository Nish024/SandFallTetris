SandFall Tetris is a physics-based puzzle game built in Unity where traditional tetrominoes crumble into individual sand grains upon landing. Instead of clearing lines, players must connect contiguous paths of a single color from the left wall to the right wall.

🎮 Core Mechanics
Granular Simulation: Blocks convert into thousands of individual pixels that follow cellular automata physics.

Rotating Container: Players use 'A' and 'D' keys to tilt the board, causing sand to slide and flow into gaps.

Pathfinding Clears: Uses a custom BFS "Island Analysis" to detect and clear color-connected paths across the board.

Responsive Gameplay: Features "Spawn Collision" logic, allowing gameplay to continue even if sand piles are high, provided the center remains clear.
