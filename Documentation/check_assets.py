"""Check the upstream files restored into this checkout, without changing them."""
import csv
import hashlib
import re
from collections import Counter
from pathlib import Path

DIRECTORY = Path(__file__).resolve().parent
PROJECT = DIRECTORY.parent
GUID_LINE = re.compile(r"^guid:\s*([0-9a-f]{32})\s*$", re.MULTILINE)


def checksum(path):
    digest = hashlib.sha256()
    with path.open("rb") as stream:
        for chunk in iter(lambda: stream.read(1024 * 1024), b""):
            digest.update(chunk)
    return digest.hexdigest()


def verify(row):
    asset = PROJECT / row["expected_path"]
    metadata = asset.with_name(asset.name + ".meta")
    if not asset.is_file():
        return "missing asset"
    if not metadata.is_file():
        return "missing .meta"
    actual = GUID_LINE.search(metadata.read_text(encoding="utf-8-sig"))
    if not actual or actual[1] != row["guid"]:
        return "GUID differs"
    if checksum(asset) != row["sha256"]:
        return "SHA-256 differs"
    return "matched"


def main():
    counts = Counter()
    with (DIRECTORY / "asset-bindings.csv").open(newline="", encoding="utf-8") as file:
        for row in csv.DictReader(file):
            result = verify(row)
            counts[result] += 1
            if result != "matched":
                print(f"{result}: {row['expected_path']}")
    print(", ".join(f"{status}: {count}" for status, count in sorted(counts.items())))
    return int(any(status != "matched" for status in counts))


if __name__ == "__main__":
    raise SystemExit(main())
