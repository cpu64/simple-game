
import json
import os
import tkinter as tk


GRID_X = 40
GRID_Y = 30
TILE_SIZE = 20
OUTPUT_FILE = "world.json"

# Block colors
GRASS_COLOR = "#4a90e2"
STONE_COLOR = "#808080"


class MapEditor:
    def __init__(self, root):
        self.root = root
        self.root.title("40x30 Map Editor")

        self.blocks = set()
        self.block_types = {}
        self.dragged_tiles = set()

        self.world_data = {
            "Tick": 0,
            "Blocks": [],
            "Entities": [],
            "NextEntityId": {
                "Value": 0
            }
        }

        self.canvas = tk.Canvas(
            root,
            width=GRID_X * TILE_SIZE,
            height=GRID_Y * TILE_SIZE,
            bg="white",
            highlightthickness=0
        )
        self.canvas.pack()

        self.draw_grid()
        self.load()

        self.canvas.bind("<Button-1>", self.start_place)
        self.canvas.bind("<B1-Motion>", self.drag_place)

        self.canvas.bind("<Button-3>", self.start_remove)
        self.canvas.bind("<B3-Motion>", self.drag_remove)

        self.canvas.bind("<ButtonRelease-1>", self.end_drag)
        self.canvas.bind("<ButtonRelease-3>", self.end_drag)

        self.root.bind("<s>", self.save)
        self.root.bind("<S>", self.save)

        info = tk.Label(
            root,
            text="Left click/drag: Place | Right click/drag: Remove | S: Save"
        )
        info.pack(pady=5)

    def draw_grid(self):
        for y in range(GRID_Y):
            for x in range(GRID_X):
                x1 = x * TILE_SIZE
                y1 = y * TILE_SIZE
                x2 = x1 + TILE_SIZE
                y2 = y1 + TILE_SIZE

                self.canvas.create_rectangle(
                    x1, y1, x2, y2,
                    fill="white",
                    outline="#cccccc",
                    tags=f"tile_{x}_{y}"
                )

    def load(self):
        if not os.path.exists(OUTPUT_FILE):
            print(f"{OUTPUT_FILE} does not exist. Starting empty.")
            return

        try:
            with open(OUTPUT_FILE, "r", encoding="utf-8") as file:
                data = json.load(file)

            self.world_data = data

            for block in data.get("Blocks", []):
                position = block.get("Position", {})

                x = position.get("X")
                y = position.get("Y")
                block_type = block.get("Type", 0)

                if (
                    isinstance(x, (int, float))
                    and isinstance(y, (int, float))
                    and int(x) == x
                    and int(y) == y
                ):
                    x = int(x)
                    y = int(y)

                    if 0 <= x < GRID_X and 0 <= y < GRID_Y:
                        self.blocks.add((x, y))
                        self.block_types[(x, y)] = block_type

            # Automatically calculate grass and stone.
            self.update_block_types()

            print(f"Loaded {len(self.blocks)} blocks from {OUTPUT_FILE}")

        except (json.JSONDecodeError, OSError) as e:
            print(f"Could not load {OUTPUT_FILE}: {e}")

    def get_tile(self, event):
        x = event.x // TILE_SIZE
        y = event.y // TILE_SIZE

        if not (0 <= x < GRID_X and 0 <= y < GRID_Y):
            return None

        return x, y

    def set_tile_color(self, x, y, color):
        self.canvas.itemconfig(
            f"tile_{x}_{y}",
            fill=color
        )

    def update_block_types(self):
        """
        A block becomes stone (Type 2) if another block
        exists directly above it.

        Otherwise, it becomes grass (Type 0).
        """

        for x, y in self.blocks:

            if (x, y - 1) in self.blocks:
                self.block_types[(x, y)] = 2
            else:
                self.block_types[(x, y)] = 0

        self.draw_blocks()

    def draw_blocks(self):
        """Draw blocks using their respective colors."""

        for x, y in self.blocks:

            block_type = self.block_types.get((x, y), 0)

            if block_type == 2:
                color = STONE_COLOR
            else:
                color = GRASS_COLOR

            self.set_tile_color(x, y, color)

    def place(self, x, y):
        if (x, y) not in self.blocks:
            self.blocks.add((x, y))
            self.block_types[(x, y)] = 0

            self.update_block_types()

    def remove(self, x, y):
        if (x, y) in self.blocks:
            self.blocks.remove((x, y))
            self.block_types.pop((x, y), None)

            self.set_tile_color(x, y, "white")

            self.update_block_types()

    def start_place(self, event):
        self.dragged_tiles.clear()

        tile = self.get_tile(event)
        if tile is None:
            return

        x, y = tile
        self.dragged_tiles.add(tile)
        self.place(x, y)

    def drag_place(self, event):
        tile = self.get_tile(event)

        if tile is None or tile in self.dragged_tiles:
            return

        self.dragged_tiles.add(tile)

        x, y = tile
        self.place(x, y)

    def start_remove(self, event):
        self.dragged_tiles.clear()

        tile = self.get_tile(event)
        if tile is None:
            return

        x, y = tile
        self.dragged_tiles.add(tile)
        self.remove(x, y)

    def drag_remove(self, event):
        tile = self.get_tile(event)

        if tile is None or tile in self.dragged_tiles:
            return

        self.dragged_tiles.add(tile)

        x, y = tile
        self.remove(x, y)

    def end_drag(self, event):
        self.dragged_tiles.clear()

    def save(self, event=None):
        self.update_block_types()

        sorted_blocks = sorted(
            self.blocks,
            key=lambda pos: (pos[1], pos[0])
        )

        self.world_data["Blocks"] = [
            {
                "Position": {
                    "X": x,
                    "Y": y
                },
                "Type": self.block_types.get((x, y), 0)
            }
            for x, y in sorted_blocks
        ]

        with open(OUTPUT_FILE, "w", encoding="utf-8") as file:
            json.dump(
                self.world_data,
                file,
                indent=2
            )

        print(f"Saved {len(sorted_blocks)} blocks to {OUTPUT_FILE}")


if __name__ == "__main__":
    root = tk.Tk()
    MapEditor(root)
    root.mainloop()
