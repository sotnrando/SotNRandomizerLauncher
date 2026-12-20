"""Build a portable archive from a clean self-contained publish directory."""
from pathlib import Path
from sys import argv
from zipfile import ZIP_DEFLATED, ZipFile, ZipInfo

runtime = argv[1]
if runtime not in ("linux-x64", "win-x64"):
    raise SystemExit("Expected linux-x64 or win-x64")
base = Path(__file__).resolve().parent / "artifacts"
source = base / runtime
output = base / f"SotNRandomizerLauncher-{runtime}.zip"
app = "SotNRandomizerLauncher" + (".exe" if runtime == "win-x64" else "")
for required in (app, "SotNRandomizerLauncher.dll", "LiveSplitBridge.exe", "baseFiles/OnlineRace.lua",
                 "baseFiles/PSX-Autosplitter.lua", "baseFiles/2.10.fast-core.zst"):
    if not (source / required).is_file():
        raise SystemExit(f"Missing {required} in {source}")

with ZipFile(output, "w", ZIP_DEFLATED) as archive:
    for file in sorted(source.rglob("*")):
        if not file.is_file():
            continue
        path = file.relative_to(source)
        # Never ship a local installation, its configuration, saves or game files.
        if len(path.parts) > 1 and path.parts[0] != "baseFiles":
            continue
        if file.name != app and len(path.parts) == 1 and not file.name.endswith(
            (".dll", ".so", ".deps.json", ".runtimeconfig.json", "LiveSplitBridge.exe", "createdump")
        ):
            continue
        if file.name == "config.ini" or file.suffix.lower() not in (".bin", ".cue", ".ppf", ".config", ".pdb"):
            entry = ZipInfo.from_file(file, path.as_posix())
            entry.create_system = 3
            entry.external_attr = (0o100755 if file.name in (app, "createdump") else 0o100644) << 16
            archive.writestr(entry, file.read_bytes(), compress_type=ZIP_DEFLATED)
print(output)
