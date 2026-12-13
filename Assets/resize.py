#!/usr/bin/env python3

import sys
from PIL import Image


def resize_sprite(input_path, pixel_size):
    img = Image.open(input_path).convert("RGBA")

    width, height = img.size

    new_width = width // pixel_size
    new_height = height // pixel_size

    if new_width == 0 or new_height == 0:
        raise ValueError(
            f"Image too small ({width}x{height}) "
            f"for pixel size {pixel_size}. "
            f"Output would be {new_width}x{new_height}."
        )

    output = Image.new("RGBA", (new_width, new_height))

    for y in range(new_height):
        for x in range(new_width):
            source_x = x * pixel_size + pixel_size // 2
            source_y = y * pixel_size + pixel_size // 2

            color = img.getpixel((source_x, source_y))
            output.putpixel((x, y), color)

    output_path = input_path.rsplit(".", 1)[0] + "_resized.png"
    output.save(output_path)

    print(f"Saved: {output_path}")
    print(f"Original: {width}x{height}")
    print(f"Output:   {new_width}x{new_height}")


if __name__ == "__main__":
    if len(sys.argv) != 3:
        print(f"Usage: {sys.argv[0]} <image_path> <pixel_size>")
        sys.exit(1)

    image_path = sys.argv[1]
    pixel_size = int(sys.argv[2])

    if pixel_size <= 0:
        sys.exit("Pixel size must be greater than zero.")

    try:
        resize_sprite(image_path, pixel_size)
    except (ValueError, OSError) as e:
        sys.exit(f"Error: {e}")
