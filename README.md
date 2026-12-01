# MATAR — Unity

New Unity implementation of MATAR, an Archero-style 3D mobile action game.

## Migration policy
- This repository is the new Unity project.
- The previous Godot project remains preserved as a read-only source/reference during migration.
- Reuse suitable original 3D assets, animations, textures, audio, and design documentation.
- Godot GDScript is not portable to Unity; gameplay systems must be implemented in C#.

## First milestone
1. Import and validate the original Ranger character and animation set.
2. Build a polished 3D Ranger test arena.
3. Verify scale, materials, rig, animation playback, camera framing, and mobile controls.
4. Only then expand the world and gameplay systems.

## Target
- Unity 6
- C#
- Mobile landscape
- Archero-style angled top-down action gameplay
- Semi-realistic chibi fantasy art direction
