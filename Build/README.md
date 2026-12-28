# Build archive

Keep each Unity player in a folder named by project version, target platform, and a
monotonically increasing build number:

```text
Build/<bundleVersion>/<platform>/build-<NNN>/
```

For Linux, keep the executable, its matching `_Data` directory, `UnityPlayer.so`,
and the native libraries together in that build folder. This makes every archived
build self-contained and prevents a new build from replacing an older one.

The current project version is `0.1.0` (`PlayerSettings.bundleVersion`). The
existing Linux artifacts `zone51_v1` and `zone51_v2` are archived as `build-001`
and `build-002`; use `build-003` for the next output. The old `zone51_v0` launcher
is retained under `legacy/incomplete` because its matching `_Data` directory is
not present.

The root of `Build/` contains a runnable copy of the latest archived Linux build
for quick launching. It currently matches `0.1.0/Linux/build-002`; refresh this
copy whenever a newer build is archived. Keep Unity's generated executable and
`_Data` names unchanged so the player can locate its data directory.

Build outputs stay ignored by Git. This file tracks the archive convention only.
