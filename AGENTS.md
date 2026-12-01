# MATAR Unity Project Rules

## Engine and language
- Use Unity 6 and C# only.
- Do not add Godot projects, GDScript, Flutter, or Dart to this repository.
- Prefer built-in Unity features unless an additional package is clearly required.

## Preserve source material
- The legacy Godot project is a separate source/reference project. Never modify or delete it as part of this Unity migration.
- Reuse original GLB/FBX models, textures, animation references, audio, and design documents when suitable.
- Do not replace original hero identity or reference assets with unrelated generated designs.

## Safe changes
- Inspect the existing project structure before editing.
- Do not rename or move files without explicit permission.
- Make focused changes; avoid unnecessary whole-file rewrites.
- Keep source assets and imported Unity assets organized and traceable.
- Do not commit generated Library, Temp, Obj, Logs, or other Unity cache/build folders.

## Validation and reporting
- Validate JSON and YAML syntax for project configuration and scene files.
- When a Unity Editor is available, open/import the project and check the Console.
- Run an actual build or automated Unity batch-mode validation when available.
- Never claim that a scene, animation, APK, or build was tested unless that test actually ran.
- Report blockers and unverified items explicitly.
