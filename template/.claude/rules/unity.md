---
paths:
  - "Assets/**/*.cs"
  - "Assets/**/*.{unity,prefab,asset,mat,controller,inputactions}"
  - "ProjectSettings/**"
  - "Packages/**"
---

# Unity rules

Before stating that an API exists, check it in existing code or in `Library/PackageCache/<package>/`. Otherwise mark it **unverified**.

## Conventions: the project's own come first
- Read two or three files in the same folder before writing a new one, and copy their naming, namespace usage,
  `[SerializeField] private` style, singleton/event patterns.
- Never impose a convention (namespaces, underscores, asmdefs, Addressables) on existing code because a guide says so.

## Lifecycle
- `Awake`: internal references.
- `OnEnable`/`OnDisable`: subscribe to and unsubscribe from external events.
- `Start`: dependencies on other objects.
- `OnDestroy`: final cleanup.
- Networked behaviours initialise in the network callbacks of their stack, not in `Start`.
- Nothing allocating in `Update`/`FixedUpdate`/`LateUpdate` (no `GetComponent`, `Find*`, LINQ): cache in `Awake`.
- Unity 6: `FindObjectOfType` is deprecated, use `FindFirstObjectByType`/`FindAnyObjectByType` outside loops.
- Unity objects compare with `== null`, never `is null` or `?.` (destroyed objects are "fake null").

## Serialized data
- Renaming a `[SerializeField]` field loses its value in every prefab and scene. Use `[FormerlySerializedAs]` only
  when a rename is validated.
- ScriptableObjects hold design data, never shared mutable runtime state.

## Scenes and prefabs: how agents change them
- Through **editor scripts** that use `Undo`, mark the scene dirty, and write a rollback log
  (`com.agentic-studio.unity-tools`). Never by hand-editing YAML.
- Instantiate prefabs for inspection in a **preview scene** (`EditorSceneManager.NewPreviewScene`), not in the open
  scene, which would dirty it.
- Overriding a prefab instance is not editing the prefab asset: say which one you did.
- New files get their `.meta` from Unity on import. Never write one.

## Packages and ProjectSettings
- Any change to `Packages/manifest.json` or `ProjectSettings/` is an architecture decision and needs the user's agreement.
