import re
import statistics
from pathlib import Path

LOG_FILES = {
    "None": "None.log",
    "Proxy": "Proxy.log",
    "Flyweight": "Flyweight.log",
    "Both": "Both.log",
}

PATTERNS = {
    "memory1": re.compile(r"Memory1 usage: ([\d.]+) MB"),
    "memory2": re.compile(r"Memory2 usage: ([\d.]+) MB"),
    "memory3": re.compile(r"Memory3 usage: ([\d.]+) MB"),
    "render": re.compile(r"Sprite Drawing took ([\d.]+) ms"),
    "frame": re.compile(r"Drawing took ([\d.]+) ms"),
}


def read_log(filename):
    data = {key: [] for key in PATTERNS}

    with open(filename, "r", encoding="utf-8") as file:
        for line in file:
            for key, pattern in PATTERNS.items():
                match = pattern.search(line)
                if match:
                    data[key].append(float(match.group(1)))

    return data


def average(values):
    return statistics.mean(values) if values else None


def fmt(value, suffix="", precision=3):
    if value is None:
        return "N/A"
    return f"{value:.{precision}f}{suffix}"


def improvement(baseline, current, lower_is_better=True):
    if baseline is None or current is None or baseline == 0:
        return None

    if lower_is_better:
        return (baseline - current) / baseline * 100

    return (current - baseline) / baseline * 100


def fmt_improvement(value):
    if value is None:
        return "N/A"
    return f"{value:+.2f}%"


results = {}

for name, filename in LOG_FILES.items():
    if not Path(filename).exists():
        print(f"Warning: {filename} not found.")
        continue

    results[name] = read_log(filename)


if "None" not in results:
    raise SystemExit("None.log is required as the baseline.")


baseline = {
    key: average(values)
    for key, values in results["None"].items()
}

print("\n" + "=" * 100)
print("BENCHMARK SUMMARY")
print("=" * 100)

headers = [
    "Configuration",
    "Samples",
    "Render (ms)",
    "Render Δ",
    "FPS*",
    "Memory (MB)",
    "Memory Δ",
    "Memory Min",
    "Memory Max",
    "Frame (ms)",
]

rows = []

for name, data in results.items():
    render = average(data["render"])
    memory = average(data["memory3"])
    frame = average(data["frame"])

    rows.append([
        name,
        len(data["render"]),
        fmt(render),
        fmt_improvement(improvement(baseline["render"], render)),
        fmt(1000 / render if render else None, precision=2),
        fmt(memory),
        fmt_improvement(improvement(baseline["memory3"], memory)),
        fmt(min(data["memory3"]) if data["memory3"] else None),
        fmt(max(data["memory3"]) if data["memory3"] else None),
        fmt(frame),
    ])


widths = [
    max(len(str(row[i])) for row in rows + [headers])
    for i in range(len(headers))
]

print(" | ".join(h.ljust(widths[i]) for i, h in enumerate(headers)))
print("-+-".join("-" * w for w in widths))

for row in rows:
    print(" | ".join(str(v).ljust(widths[i]) for i, v in enumerate(row)))


print("\n" + "=" * 100)
print("MEMORY BREAKDOWN")
print("=" * 100)

memory_headers = [
    "Configuration",
    "Before (MB)",
    "After Blocks (MB)",
    "After Entities (MB)",
    "Entity Allocation (MB)",
]

memory_rows = []

for name, data in results.items():
    m1 = average(data["memory1"])
    m2 = average(data["memory2"])
    m3 = average(data["memory3"])

    delta = m3 - m2 if m2 is not None and m3 is not None else None

    memory_rows.append([
        name,
        fmt(m1),
        fmt(m2),
        fmt(m3),
        fmt(delta),
    ])

widths = [
    max(len(str(row[i])) for row in memory_rows + [memory_headers])
    for i in range(len(memory_headers))
]

print(" | ".join(h.ljust(widths[i]) for i, h in enumerate(memory_headers)))
print("-+-".join("-" * w for w in widths))

for row in memory_rows:
    print(" | ".join(str(v).ljust(widths[i]) for i, v in enumerate(row)))


print("\n" + "=" * 100)
print("DETAILED STATISTICS")
print("=" * 100)

for name, data in results.items():
    print(f"\n{name}:")

    for key, values in data.items():
        if not values:
            print(f"  {key}: No data")
            continue

        print(
            f"  {key}: "
            f"Average={statistics.mean(values):.3f}, "
            f"Min={min(values):.3f}, "
            f"Max={max(values):.3f}, "
            f"Samples={len(values)}"
        )


print("\n* FPS = 1000 / average sprite rendering time.")
print("  This is rendering throughput, not actual game FPS.")
print("  Memory measurements represent managed .NET memory, not GPU memory.")
print("=" * 100)
