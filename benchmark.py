import re
import statistics
import sys

LOG_FILE = "client.log"

memory1 = []
memory2 = []
memory3 = []
render_times = []

patterns = {
    "memory1": re.compile(r"Memory1 usage: ([\d.]+) MB"),
    "memory2": re.compile(r"Memory2 usage: ([\d.]+) MB"),
    "memory3": re.compile(r"Memory3 usage: ([\d.]+) MB"),
    "render": re.compile(r"Sprite Drawing took ([\d.]+) ms"),
}

with open(LOG_FILE, "r", encoding="utf-8") as file:
    for line in file:
        for name, pattern in patterns.items():
            match = pattern.search(line)

            if match:
                value = float(match.group(1))

                if name == "memory1":
                    memory1.append(value)
                elif name == "memory2":
                    memory2.append(value)
                elif name == "memory3":
                    memory3.append(value)
                elif name == "render":
                    render_times.append(value)


def report(name, values, unit):
    if not values:
        print(f"{name}: No data found")
        return

    print(f"{name}:")
    print(f"  Samples: {len(values)}")
    print(f"  Average: {statistics.mean(values):.3f} {unit}")
    print(f"  Minimum: {min(values):.3f} {unit}")
    print(f"  Maximum: {max(values):.3f} {unit}")
    print()


print("========== BENCHMARK RESULTS ==========\n")

report("Memory before rendering", memory1, "MB")
report("Memory after blocks", memory2, "MB")
report("Memory after entities", memory3, "MB")
report("Sprite rendering time", render_times, "ms")

if render_times:
    avg = statistics.mean(render_times)
    print(f"Estimated rendering FPS: {1000 / avg:.2f}")

print("\n========== TABLE ROW ==========")

if render_times and memory3:
    print(
        f"XXXX | "
        f"{statistics.mean(render_times):.3f} ms | "
        f"{statistics.mean(memory3):.3f} MB"
    )
