"""Generate the RightStage application icon (no third-party assets needed)."""
from pathlib import Path

from PIL import Image, ImageDraw, ImageFilter


SIZE = 1024
OUT = Path(__file__).resolve().parent.parent / "assets" / "app.ico"


def rounded_mask(size: int, radius: int) -> Image.Image:
    mask = Image.new("L", (size, size), 0)
    ImageDraw.Draw(mask).rounded_rectangle((0, 0, size - 1, size - 1), radius, fill=255)
    return mask


def vertical_gradient(size: int, top: tuple[int, int, int], bottom: tuple[int, int, int]) -> Image.Image:
    img = Image.new("RGB", (1, size))
    px = img.load()
    for y in range(size):
        t = y / (size - 1)
        px[0, y] = tuple(round(a + (b - a) * t) for a, b in zip(top, bottom))
    return img.resize((size, size))


def main() -> None:
    canvas = Image.new("RGBA", (SIZE, SIZE), (0, 0, 0, 0))
    mask = rounded_mask(SIZE, 228)

    # Vivid azure background: stays clearly blue even when Windows downscales the
    # icon to 16 px in the notification area.
    bg = vertical_gradient(SIZE, (58, 166, 255), (17, 88, 232)).convert("RGBA")
    glow = Image.new("RGBA", (SIZE, SIZE), (0, 0, 0, 0))
    ImageDraw.Draw(glow).ellipse((100, 0, 840, 720), fill=(190, 232, 255, 120))
    glow = glow.filter(ImageFilter.GaussianBlur(120))
    bg = Image.alpha_composite(bg, glow)
    canvas.paste(bg, (0, 0), mask)
    d = ImageDraw.Draw(canvas)

    # Subtle inner highlight along the top edge.
    d.rounded_rectangle((18, 18, SIZE - 19, SIZE - 19), 212, outline=(230, 245, 255, 105), width=8)

    # Back window (previous stage), slightly receded.
    d.rounded_rectangle((88, 190, 672, 798), 58, fill=(9, 72, 190, 220), outline=(200, 232, 255, 150), width=8)

    # Foreground window, bright and clean.
    d.rounded_rectangle((148, 132, 736, 756), 64, fill=(244, 249, 255, 255), outline=(255, 255, 255, 255), width=8)
    # Window title bar dots and divider.
    for i, color in enumerate(((255, 98, 92), (255, 190, 76), (65, 201, 123))):
        cx = 216 + i * 48
        d.ellipse((cx - 14, 196 - 14, cx + 14, 196 + 14), fill=color + (255,))
    d.line((148, 250, 736, 250), fill=(210, 223, 241, 255), width=10)
    # Abstract page content lines.
    d.rounded_rectangle((214, 318, 582, 350), 16, fill=(79, 112, 158, 255))
    for i, width in enumerate((424, 382, 304)):
        y = 414 + i * 68
        d.rounded_rectangle((214, y, 214 + width, y + 28), 14, fill=(158, 180, 212, 255))
    # Accent tile at the bottom of the foreground window.
    d.rounded_rectangle((214, 602, 430, 694), 26, fill=(52, 120, 246, 255))

    # Right-side stage strip: three recent windows, the top one active.
    strip_x0, strip_x1 = 770, 928
    cards = ((136, 332, (255, 255, 255, 255)), (392, 548, (185, 224, 255, 245)), (602, 748, (185, 224, 255, 245)))
    for top, bottom, fill in cards:
        d.rounded_rectangle((strip_x0, top, strip_x1, bottom), 34, fill=fill, outline=(188, 214, 255, 145), width=6)
    # Tiny highlight bar on the active right-hand card.
    d.rounded_rectangle((790, 168, 908, 230), 18, fill=(255, 255, 255, 245))
    d.rounded_rectangle((793, 420, 904, 436), 8, fill=(225, 240, 255, 215))
    d.rounded_rectangle((793, 460, 904, 476), 8, fill=(225, 240, 255, 165))

    # Export a multi-resolution ICO for the executable and notification area.
    sizes = [256, 128, 64, 48, 40, 32, 24, 20, 16]
    frames = [canvas.resize((s, s), Image.Resampling.LANCZOS) for s in sizes]
    OUT.parent.mkdir(parents=True, exist_ok=True)
    frames[0].save(OUT, format="ICO", sizes=[(s, s) for s in sizes], append_images=frames[1:])
    # Also export plain RGBA PNGs. The tray icon is built at runtime from this PNG
    # via GetHicon(), avoiding .NET Framework's limited ICO-stream parser.
    frames[-1].save(OUT.parent / "tray-16.png", optimize=True)
    frames[-3].save(OUT.parent / "app-32.png", optimize=True)
    print(f"Wrote {OUT} ({OUT.stat().st_size} bytes)")


if __name__ == "__main__":
    main()
