#!/usr/bin/env python3
"""Dependency-free quality gate for Fishing Almanac."""
from __future__ import annotations

import json
import re
import subprocess
import sys
from pathlib import Path

ROOT = Path(__file__).resolve().parents[1]
TESTS = ROOT / "tests"
TMOD = Path.home() / "Documents" / "My Games" / "Terraria" / "tModLoader" / "Mods" / "FishingAlmanac.tmod"

checks = 0
problems: list[str] = []


def check(name: str, ok: bool) -> None:
    global checks
    checks += 1
    if not ok:
        problems.append(name)


def read(rel: str) -> str:
    return (ROOT / rel).read_text(encoding="utf-8")


required = [
    "build.txt", "description.txt", "FishingAlmanac.csproj", "README.md",
    "LICENSE", ".gitignore", "manifest.json",
    "Localization/en-US.hjson", "Localization/ru-RUS.hjson",
    "src/FishingAlmanac.cs", "src/AlmanacConfig.cs", "src/AlmanacPlayer.cs",
    "src/AlmanacCommand.cs", "src/Core/AlmanacMath.cs", "src/Core/CatchEntry.cs",
    "src/Core/ConditionsSnapshot.cs", "src/Core/Texts.cs",
    "src/UI/UiParts.cs", "src/UI/AlmanacBookState.cs", "src/UI/AlmanacPostcardState.cs",
    "tests/tests.csproj", "tests/Program.cs",
]
for rel in required:
    check("missing " + rel, (ROOT / rel).is_file())

try:
    manifest = json.loads(read("manifest.json"))
    check("manifest id", manifest.get("id") == "FishingAlmanac")
    check("manifest offline", manifest.get("offline") is True and manifest.get("network") is False)
    check("manifest locales", manifest.get("locales") == ["en-US", "ru-RUS"])
except Exception:  # noqa: BLE001
    check("manifest json", False)

csproj = read("FishingAlmanac.csproj")
check("assembly name matches mod folder", "<AssemblyName>FishingAlmanac</AssemblyName>" in csproj)

build = read("build.txt")
for line in ["displayName = Fishing Almanac", "author = GreenField", "version = 1.0", "side = Client"]:
    check("build.txt: " + line, line in build)

desc = read("description.txt")
check("description EN", "Fishing Almanac is a quiet, read-only journal" in desc)
check("description RU", "Альманах рыбалки — тихий журнал" in desc)
check("description single player EN", "Single player only" in desc)
check("description single player RU", "Только одиночная игра" in desc)

for culture in ["en-US", "ru-RUS"]:
    loc = read(f"Localization/{culture}.hjson")
    check(culture + " mod name key", '"FishingAlmanac"' in loc)
    for key in ["OpenAlmanac", "BiteWindow", "Postcard", "MaxEntries", "TextScale", "CloseWithEscape"]:
        check(culture + " key " + key, key in loc)

texts = read("src/Core/Texts.cs")
pairs = re.findall(r'\["([^"]+)"\]\s*=\s*new\[\]\s*\{\s*"([^"]*)"\s*,\s*"([^"]*)"\s*\}', texts)
check("text pairs >= 50", len(pairs) >= 50)
for key, en, ru in pairs:
    check("EN text " + key, bool(en.strip()))
    check("RU text " + key, bool(ru.strip() and ru.strip() != en.strip()))

sources = sorted((ROOT / "src").rglob("*.cs"))
all_source = "\n".join(p.read_text(encoding="utf-8") for p in sources)
for token in [
    "KeybindLoader.RegisterKeybind", "ProcessTriggers", "ModifyFishingAttempt",
    "CatchFish", "SaveData", "LoadData", "TagCompound", "IngameFancyUI.OpenUIState",
    "AlmanacConfig", "ModCommand", "Lang.GetItemNameValue",
]:
    check("uses " + token, token in all_source)

banned = [
    r"\bHttpClient\b", r"\bWebClient\b", r"\bSocket\b", r"\bTcpClient\b",
    r"\bUdpClient\b", r"\bHarmony\b", r"\bHarmonyLib\b", r"\bPatchAll\b",
    r"\brolledItemDrop\s*=", r"\brolledEnemySpawn\s*=",
    r"\bMain\.(raining|dayTime|time|moonPhase)\s*=",
    r"\b(itemDrop|npcSpawn|sonar|sonarPosition)\s*=",
    r"\battempt\.(common|uncommon|rare|veryrare|legendary|crate|fishingLevel|waterQuality)\s*=",
    r"\bPlayer\.position\s*=", r"\bGetPacket\(", r"\bNetMessage\.",
]
for pattern in banned:
    check("banned pattern " + pattern, re.search(pattern, all_source) is None)

for key in ["J", "G", "P"]:
    check("default key " + key, f"Keys.{key}" in read("src/FishingAlmanac.cs"))

readme = read("README.md")
check("README EN", "## English" in readme)
check("README RU", "## Русский" in readme)
check("README offline", "offline" in readme.lower() or "офлайн" in readme.lower())

try:
    result = subprocess.run(
        ["dotnet", "run", "--project", str(TESTS / "tests.csproj"), "-c", "Release"],
        capture_output=True, text=True, timeout=300, cwd=str(ROOT),
    )
    check("tests exit code", result.returncode == 0)
    check("tests ALL OK", "ALL OK" in (result.stdout + result.stderr))
    if result.returncode != 0:
        problems.append("test output: " + (result.stdout + result.stderr)[-1200:])
except Exception as exc:  # noqa: BLE001 - quality gate should report, not crash
    check("tests runnable", False)
    problems.append("tests error: " + str(exc))

check("tmod exists", TMOD.is_file())
if TMOD.is_file():
    data = TMOD.read_bytes()
    check("tmod size", len(data) > 10000)
    for marker in [b"Localization", b"en-US.hjson", b"ru-RUS.hjson", b"description.txt"]:
        check("tmod contains " + marker.decode(), marker in data)
    for marker in [b"tests/bin", b"tests/obj", b"AlmanacTests.dll", b"terraria-fishing-almanac.dll"]:
        check("tmod excludes " + marker.decode(), marker not in data)
    check("tmod has correct assembly", b"FishingAlmanac.dll" in data)

check("namespace root matches mod", "namespace FishingAlmanac;" in read("src/FishingAlmanac.cs"))
check("no legacy namespace", "GreenField.FishingAlmanac" not in all_source)

print(f"checks={checks} problems={len(problems)}")
for problem in problems:
    print("FAIL " + problem)
print("ALL OK" if not problems else "FAILED")
sys.exit(0 if not problems else 1)

