#!/usr/bin/env python3
"""Static quality gate for Diary. Runs without .NET: python tools/verify.py."""

from __future__ import annotations

import json
import re
import sys
from pathlib import Path

ROOT = Path(__file__).resolve().parent.parent
SRC = ROOT / "src"
I18N = ROOT / "i18n"

errors: list[str] = []
checks: list[str] = []


def check(condition: bool, message: str) -> None:
    if condition:
        checks.append(message)
    else:
        errors.append(message)


def load_json(path: Path) -> dict:
    try:
        data = json.loads(path.read_text(encoding="utf-8"))
    except (OSError, json.JSONDecodeError) as exc:
        errors.append(f"{path.name}: invalid JSON ({exc})")
        return {}
    check(isinstance(data, dict), f"{path.name}: JSON object")
    return data if isinstance(data, dict) else {}


manifest = load_json(ROOT / "manifest.json")
config = load_json(ROOT / "config.json")
locales = {path.stem: load_json(path) for path in sorted(I18N.glob("*.json"))}

for field in ("Name", "Author", "Version", "Description", "UniqueID", "EntryDll", "MinimumApiVersion", "MinimumGameVersion"):
    check(bool(manifest.get(field)), f"manifest.json: {field} present")

check(manifest.get("UniqueID") == "GreenField.Diary", "manifest UniqueID is GreenField.Diary")
check(manifest.get("UpdateKeys") == [], "no unverified platform UpdateKeys")

csproj = (ROOT / "GreenField.Diary.csproj").read_text(encoding="utf-8", errors="replace")
assembly = re.search(r"<AssemblyName>([^<]+)</AssemblyName>", csproj)
check(
    bool(manifest.get("EntryDll")) and assembly is not None and manifest["EntryDll"] == assembly.group(1) + ".dll",
    "manifest EntryDll matches AssemblyName",
)
check("Pathoschild.Stardew.ModBuildConfig" in csproj, "SMAPI build config package referenced")
check("<TargetFramework>net6.0</TargetFramework>" in csproj, "targets net6.0")
check("{HintPathFromItem};{TargetFrameworkDirectory};{RawFileName}" in csproj, "game references cannot be shadowed by stubs")

for key in ("ToggleKey", "PostcardKey", "DaysToShow", "KeepDays", "Scale", "ShowEnergy", "ShowShipments"):
    check(key in config, f"config.json: {key} present")
check(isinstance(config.get("ToggleKey"), str) and bool(config["ToggleKey"]), "config.json: ToggleKey set")
check(isinstance(config.get("PostcardKey"), str) and bool(config["PostcardKey"]), "config.json: PostcardKey set")
check(config.get("ToggleKey") != config.get("PostcardKey"), "config.json: UI keys are distinct")
check(isinstance(config.get("DaysToShow"), int) and config["DaysToShow"] >= 2, "config.json: DaysToShow >= 2")
check(isinstance(config.get("KeepDays"), int) and config["KeepDays"] >= 7, "config.json: KeepDays >= 7")
check(isinstance(config.get("Scale"), (int, float)) and 0.7 <= config["Scale"] <= 1.4, "config.json: Scale in supported range")

check("default" in locales, "default locale present")
check("ru" in locales, "Russian locale present")
if "default" in locales and "ru" in locales:
    check(set(locales["default"]) == set(locales["ru"]), "locale key parity (default/ru)")
    for key, value in locales["default"].items():
        check(bool(str(value).strip()), f"default.json: {key} not empty")
    for key, value in locales["ru"].items():
        check(bool(str(value).strip()), f"ru.json: {key} not empty")

source_files = sorted(SRC.rglob("*.cs"))
check(len(source_files) >= 8, f"source files present ({len(source_files)})")
sources = "\n".join(path.read_text(encoding="utf-8") for path in source_files)

used_keys = set(re.findall(r'\bT\(\s*"([^"]+)"\s*\)', sources))
default_keys = set(locales.get("default", {}))
missing = sorted(used_keys - default_keys)
check(not missing, f"all T() keys defined in default.json (missing: {missing})")

required_keys = {
    "title", "subtitle", "empty", "empty.hint", "entry.position",
    "mood.great", "mood.good", "mood.quiet", "mood.hard",
    "line.open.sun", "line.open.rain", "line.open.storm", "line.open.snow", "line.open.unknown",
    "line.money.positive", "line.money.negative", "line.money.flat",
    "line.shipping", "line.energy.high", "line.energy.mid", "line.energy.low", "line.season.end",
    "stat.net", "stat.shipped", "stat.energy", "footer.hint", "footer.card",
    "label.postcard", "signoff",
}
missing_required = sorted(required_keys - default_keys)
check(not missing_required, f"required prose keys present (missing: {missing_required})")

mapper = (SRC / "Core" / "CategoryMapper.cs").read_text(encoding="utf-8")
category_keys = set(re.findall(r'\[-\d+\]\s*=\s*"([a-z]+)"', mapper)) | {"other"}
missing_categories = sorted(f"category.{key}" for key in category_keys if f"category.{key}" not in default_keys)
check(not missing_categories, f"all category keys translated (missing: {missing_categories})")

for season in range(4):
    check(f"season.{season}" in default_keys, f"season.{season} translated")

for key in default_keys:
    if key.startswith("line.") or key in ("entry.position", "footer.hint", "footer.card"):
        check(re.search(r"\{\d+\}", locales["default"][key]) is not None, f"default.json: {key} has format slot")

for path in source_files:
    text = path.read_text(encoding="utf-8")
    check(text.count("{") == text.count("}"), f"{path.name}: braces balanced")
    check(text.count("(") == text.count(")"), f"{path.name}: parentheses balanced")

forbidden = ("HttpClient", "WebRequest", "WebClient", "System.Net.Sockets", "UnityWebRequest", "Harmony", "harmony")
hits = [token for token in forbidden if token in sources]
check(not hits, f"no network/patching calls in mod source (found: {hits})")
check("WriteSaveData" in sources and "ReadSaveData" in sources, "uses SMAPI save-data API only")

check((ROOT / "README.md").is_file(), "README.md present")
check((ROOT / "LICENSE").is_file(), "LICENSE present")
check((ROOT / "i18n" / "ru.json").is_file(), "Russian translation shipped")
check((ROOT / "tests" / "tests.csproj").is_file(), "dependency-free test project present")

for message in checks:
    print(f"  OK   {message}")
for message in errors:
    print(f"  ERR  {message}")

print(f"\n{len(checks)} passed, {len(errors)} failed")
sys.exit(1 if errors else 0)
