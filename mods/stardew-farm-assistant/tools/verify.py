"""Static checks for Farm Assistant. Pure stdlib, no game required."""
from __future__ import annotations

import json
import re
from pathlib import Path

ROOT = Path(__file__).resolve().parent.parent
passed = failed = 0


def check(name: str, ok: bool) -> None:
    global passed, failed
    if ok:
        passed += 1
        print(f"  OK   {name}")
    else:
        failed += 1
        print(f" FAIL  {name}")


def load_json(relative: str) -> dict:
    return json.loads((ROOT / relative).read_text(encoding="utf-8"))


def source_text() -> str:
    return "\n".join(p.read_text(encoding="utf-8") for p in (ROOT / "src").rglob("*.cs"))


def main() -> int:
    manifest = load_json("manifest.json")
    config = load_json("config.json")
    en = load_json("i18n/default.json")
    ru = load_json("i18n/ru.json")
    source = source_text()

    for key in ("Name", "Author", "Version", "Description", "UniqueID", "EntryDll", "MinimumApiVersion", "MinimumGameVersion"):
        check(f"manifest {key} present", bool(manifest.get(key)))
    check("EntryDll matches assembly", manifest["EntryDll"] == "GreenField.FarmAssistant.dll")
    check("build package referenced", "Pathoschild.Stardew.ModBuildConfig" in (ROOT / "GreenField.FarmAssistant.csproj").read_text(encoding="utf-8"))
    check("AssemblySearchPaths pinned", "{HintPathFromItem}" in (ROOT / "GreenField.FarmAssistant.csproj").read_text(encoding="utf-8"))
    check("locale key parity", set(en) == set(ru))
    check("all config toggles present", all(k in config for k in ("ShowMorningBriefing", "WateringReminder", "LowEnergyWarning", "LowEnergyThreshold", "WarningTime")))
    check("source files present", len(list((ROOT / "src").rglob("*.cs"))) >= 2)
    check("no network calls in source", not re.search(r"\b(HttpClient|WebClient|WebRequest|Socket)\b", source))

    used_keys = set(re.findall(r'T\("([^"]+)"\)', source))
    used_keys |= {"season." + str(i) for i in range(4) if re.search(r'"season\." \+', source)}
    check("all translation keys defined", not (used_keys - set(en)))
    check("no placeholders", not re.search(r"your[-_]", (ROOT / "manifest.json").read_text(encoding="utf-8")))

    print(f"\n{passed} passed, {failed} failed")
    return 0 if failed == 0 else 1


if __name__ == "__main__":
    raise SystemExit(main())
