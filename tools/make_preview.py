#!/usr/bin/env python3
"""Generate docs/preview.png, the README hero mockup for Win Stage Manager."""

from __future__ import annotations

import math
import os
from pathlib import Path

import numpy as np
from PIL import Image, ImageDraw, ImageFilter, ImageFont


ROOT = Path(__file__).resolve().parent.parent
OUT = ROOT / "docs" / "preview.png"
WINDIR = Path(os.environ.get("WINDIR", r"C:\Windows"))
FONT_DIR = WINDIR / "Fonts"

W, H = 1600, 925
SS = 2
RW, RH = W * SS, H * SS

_font_cache: dict[tuple[str, float], ImageFont.FreeTypeFont] = {}


def get_font(name: str, size: float) -> ImageFont.FreeTypeFont:
    key = (name, size)
    if key not in _font_cache:
        path = FONT_DIR / name
        if not path.exists():
            raise FileNotFoundError(f"Required font not found: {path}")
        _font_cache[key] = ImageFont.truetype(str(path), max(1, int(round(size * SS))))
    return _font_cache[key]


def px(value: float) -> int:
    return int(round(value * SS))


class Painter:
    def __init__(self, image: Image.Image):
        self.img = image
        self.d = ImageDraw.Draw(image)

    def rr(self, box, radius, fill=None, outline=None, width=1.0):
        self.d.rounded_rectangle(
            [px(v) for v in box],
            radius=px(radius),
            fill=fill,
            outline=outline,
            width=max(1, px(width)) if outline is not None else 1,
        )

    def rect(self, box, fill):
        self.d.rectangle([px(v) for v in box], fill=fill)

    def ellipse(self, box, fill=None, outline=None, width=1.0):
        self.d.ellipse(
            [px(v) for v in box],
            fill=fill,
            outline=outline,
            width=max(1, px(width)) if outline is not None else 1,
        )

    def polygon(self, points, fill):
        self.d.polygon([(px(x), px(y)) for x, y in points], fill=fill)

    def line(self, points, fill, width=1.0, rounded=False):
        self.d.line(
            [(px(x), px(y)) for x, y in points],
            fill=fill,
            width=max(1, px(width)),
            joint="curve",
        )
        if rounded:
            r = width / 2.0
            for x, y in points:
                self.ellipse((x - r, y - r, x + r, y + r), fill=fill)

    def arc(self, box, start, end, fill, width=1.0):
        self.d.arc([px(v) for v in box], start=start, end=end, fill=fill, width=max(1, px(width)))

    def text(self, x, y, value, font_name, size, fill, anchor="la"):
        self.d.text((px(x), px(y)), value, font=get_font(font_name, size), fill=fill, anchor=anchor)

    def text_width(self, value, font_name, size):
        return get_font(font_name, size).getlength(value) / SS

    def shadow(self, box, radius, blur, color=(0, 0, 0), opacity=90, offset=(0, 10), spread=0):
        x0, y0, x1, y1 = box
        dx, dy = offset
        pad = blur * 3 + max(abs(dx), abs(dy)) + spread + 8
        left = int(math.floor((x0 + dx - spread - pad) * SS))
        top = int(math.floor((y0 + dy - spread - pad) * SS))
        right = int(math.ceil((x1 + dx + spread + pad) * SS))
        bottom = int(math.ceil((y1 + dy + spread + pad) * SS))
        layer = Image.new("RGBA", (right - left, bottom - top), (0, 0, 0, 0))
        ld = ImageDraw.Draw(layer)
        ld.rounded_rectangle(
            [
                int(round((x0 + dx - spread) * SS)) - left,
                int(round((y0 + dy - spread) * SS)) - top,
                int(round((x1 + dx + spread) * SS)) - left,
                int(round((y1 + dy + spread) * SS)) - top,
            ],
            radius=px(radius + spread),
            fill=color + (opacity,),
        )
        layer = layer.filter(ImageFilter.GaussianBlur(px(blur)))
        dx0, dy0 = max(0, left), max(0, top)
        dx1, dy1 = min(self.img.width, right), min(self.img.height, bottom)
        if dx1 <= dx0 or dy1 <= dy0:
            return
        if (dx0, dy0, dx1, dy1) != (left, top, right, bottom):
            layer = layer.crop((dx0 - left, dy0 - top, dx1 - left, dy1 - top))
        self.img.alpha_composite(layer, (dx0, dy0))


def build_wallpaper() -> Image.Image:
    y, x = np.mgrid[0:H, 0:W].astype(np.float32)
    u = x / (W - 1)
    v = y / (H - 1)
    top = np.array([8, 112, 224], dtype=np.float32)
    bottom = np.array([68, 187, 247], dtype=np.float32)
    t = np.clip(0.16 + 0.58 * v + 0.25 * u, 0, 1)[..., None]
    rgb = top * (1 - t) + bottom * t

    def glow(cx, cy, rx, ry, color, strength):
        d = np.exp(-(((u - cx) / rx) ** 2 + ((v - cy) / ry) ** 2))
        return d[..., None] * np.array(color, dtype=np.float32) * strength

    rgb += glow(0.14, 0.10, 0.46, 0.55, (78, 214, 255), 0.46)
    rgb += glow(0.90, 0.60, 0.34, 0.55, (94, 228, 255), 0.22)
    rgb += glow(0.02, 0.94, 0.36, 0.25, (-12, -48, -10), 0.48)

    for freq, phase, center, amp, width, color, strength in (
        (4.6, 0.35, 0.62, 0.18, 0.085, (125, 218, 255), 0.26),
        (3.2, 2.10, 0.36, 0.14, 0.070, (94, 197, 255), 0.20),
        (5.8, 4.20, 0.86, 0.10, 0.055, (161, 235, 255), 0.18),
    ):
        band = np.exp(-((v - (center + amp * np.sin(u * freq + phase))) ** 2) / (2 * width**2))
        rgb += band[..., None] * np.array(color, dtype=np.float32) * strength

    rgb = np.clip(rgb, 0, 255).astype(np.uint8)
    bg = Image.fromarray(rgb, "RGB").resize((RW, RH), Image.Resampling.BICUBIC)
    return bg.convert("RGBA")


def draw_nav_icon(p: Painter, kind: str, cx: float, cy: float, color):
    if kind == "grid":
        for dx in (-5.5, 1.5):
            for dy in (-5.5, 1.5):
                p.rr((cx + dx, cy + dy, cx + dx + 4, cy + dy + 4), 1.2, fill=color)
    elif kind == "folder":
        p.rr((cx - 7, cy - 5, cx + 7, cy + 6), 2.2, outline=color, width=1.6)
        p.line([(cx - 6, cy - 2), (cx - 2, cy - 2), (cx, cy - 5), (cx + 5, cy - 5)], color, 1.4, rounded=True)
    elif kind == "check":
        p.ellipse((cx - 7, cy - 7, cx + 7, cy + 7), outline=color, width=1.7)
        p.line([(cx - 3.5, cy + 0.2), (cx - 0.8, cy + 3), (cx + 4, cy - 3)], color, 1.7, rounded=True)
    elif kind == "chart":
        p.line([(cx - 7, cy + 6), (cx + 7, cy + 6)], color, 1.5, rounded=True)
        p.line([(cx - 4, cy + 2), (cx - 4, cy - 1)], color, 2.2, rounded=True)
        p.line([(cx, cy + 2), (cx, cy - 5)], color, 2.2, rounded=True)
        p.line([(cx + 4, cy + 2), (cx + 4, cy - 2.5)], color, 2.2, rounded=True)
    else:
        p.rr((cx - 5.5, cy - 7, cx + 5.5, cy + 7), 2, outline=color, width=1.6)
        p.line([(cx - 3, cy - 2.5), (cx + 3, cy - 2.5)], color, 1.3, rounded=True)
        p.line([(cx - 3, cy + 0.5), (cx + 3, cy + 0.5)], color, 1.3, rounded=True)
        p.line([(cx - 3, cy + 3.5), (cx + 1, cy + 3.5)], color, 1.3, rounded=True)


def draw_metric_icon(p: Painter, kind: str, box, color, tint):
    x0, y0, x1, y1 = box
    p.rr(box, 13, fill=tint)
    cx = (x0 + x1) / 2
    cy = (y0 + y1) / 2
    if kind == "layers":
        p.rr((cx - 10, cy - 8, cx + 4, cy + 2), 2.5, outline=color, width=1.8)
        p.rr((cx - 4, cy - 1, cx + 10, cy + 9), 2.5, fill=tint, outline=color, width=1.8)
    elif kind == "check":
        p.ellipse((cx - 10, cy - 10, cx + 10, cy + 10), outline=color, width=2)
        p.line([(cx - 5, cy), (cx - 1.2, cy + 4), (cx + 5.5, cy - 4)], color, 2.1, rounded=True)
    else:
        p.ellipse((cx - 10, cy - 10, cx + 10, cy + 10), outline=color, width=2)
        p.line([(cx, cy - 5.5), (cx, cy), (cx + 4.5, cy + 2.5)], color, 2.0, rounded=True)


def draw_main_window(canvas: Image.Image):
    wx0, wy0, wx1, wy1 = 64, 42, 1312, 886
    canvas_shadow = Painter(canvas)
    canvas_shadow.shadow((wx0, wy0, wx1, wy1), 16, 24, (2, 20, 52), 105, (0, 15))

    win = Image.new("RGBA", (RW, RH), (0, 0, 0, 0))
    p = Painter(win)
    p.rr((wx0, wy0, wx1, wy1), 16, fill=(250, 252, 255))
    p.rect((wx0, wy0, wx0 + 288, wy1), fill=(244, 247, 252))
    p.rect((wx0 + 288, wy0, wx0 + 289, wy1), fill=(231, 238, 247))

    # Sidebar brand
    bx, by, bs = 98, 84, 40
    p.rr((bx, by, bx + bs, by + bs), 12, fill=(47, 128, 255))
    p.rr((bx + 9, by + 10, bx + 25, by + 24), 3.5, outline=(255, 255, 255), width=2.0)
    p.rr((bx + 16, by + 17, bx + 32, by + 31), 3.5, fill=(255, 255, 255))
    p.rr((bx + 19, by + 21, bx + 29, by + 23), 1, fill=(47, 128, 255))
    p.text(150, 104, "项目工作台", "msyhbd.ttc", 22, (27, 42, 61), "lm")

    navs = [
        ("工作台", "grid", True),
        ("我的项目", "folder", False),
        ("设计评审", "check", False),
        ("数据报表", "chart", False),
        ("团队文档", "doc", False),
    ]
    ny = 162
    for label, kind, selected in navs:
        if selected:
            p.rr((82, ny, 332, ny + 46), 12, fill=(226, 239, 255))
        color = (47, 128, 255) if selected else (125, 142, 164)
        draw_nav_icon(p, kind, 110, ny + 23, color)
        p.text(138, ny + 23, label, "msyhbd.ttc" if selected else "msyh.ttc", 15, (24, 105, 220) if selected else (70, 86, 107), "lm")
        ny += 54

    p.text(104, 472, "最近项目", "msyhbd.ttc", 12.5, (144, 158, 178), "lm")
    p.ellipse((300, 468, 304, 472), fill=(163, 175, 191))
    p.ellipse((308, 468, 312, 472), fill=(163, 175, 191))
    projects = [
        ((47, 128, 255), "Windows 客户端", "刚刚"),
        ((232, 79, 142), "设计系统 2.0", "12 分钟"),
        ((245, 158, 11), "增长实验", "1 小时"),
        ((139, 108, 252), "团队周报", "昨天"),
    ]
    py = 504
    for color, name, when in projects:
        p.rr((104, py + 15, 115, py + 26), 3.5, fill=color)
        p.text(132, py + 21, name, "msyh.ttc", 14.5, (63, 80, 102), "lm")
        p.text(312, py + 21, when, "msyh.ttc", 11.5, (150, 164, 183), "rm")
        py += 44

    p.line([(96, 774), (322, 774)], (229, 236, 245), 1.0)
    p.ellipse((96, 800, 140, 844), fill=(106, 124, 255))
    p.ellipse((102, 806, 134, 838), fill=(132, 149, 255))
    p.text(118, 822, "林", "msyhbd.ttc", 18, (255, 255, 255), "mm")
    p.text(152, 812, "林晓", "msyhbd.ttc", 15, (29, 45, 67), "lm")
    p.text(152, 834, "产品设计 · 在线", "msyh.ttc", 11.5, (128, 145, 167), "lm")
    p.ellipse((304, 821, 312, 829), fill=(22, 183, 134))

    # Window controls
    control = (130, 145, 166)
    p.line([(1236, 62), (1248, 62)], control, 1.35, rounded=True)
    p.rr((1260, 55, 1271, 66), 1.5, outline=control, width=1.25)
    p.line([(1282, 55.5), (1293, 66.5)], control, 1.35, rounded=True)
    p.line([(1293, 55.5), (1282, 66.5)], control, 1.35, rounded=True)

    # Main header
    p.text(392, 72, "工作台  /  项目概览", "msyh.ttc", 12.5, (147, 162, 182), "lm")
    p.text(392, 104, "台前调度 · 项目概览", "msyhbd.ttc", 30, (24, 38, 58), "lm")
    p.text(393, 142, "把常用的窗口留在手边，专注当前工作。", "msyh.ttc", 14, (116, 132, 154), "lm")

    # Sync pill + primary button
    p.rr((1034, 96, 1130, 128), 16, fill=(231, 248, 241))
    p.ellipse((1047, 108, 1055, 116), fill=(22, 183, 134))
    p.text(1063, 112, "已同步", "msyh.ttc", 12.5, (19, 151, 112), "lm")
    p.shadow((1150, 92, 1274, 132), 12, 8, (26, 107, 255), 55, (0, 4))
    p.rr((1150, 92, 1274, 132), 12, fill=(47, 128, 255))
    p.line([(1169, 112), (1181, 112)], (255, 255, 255), 1.8, rounded=True)
    p.line([(1175, 106), (1175, 118)], (255, 255, 255), 1.8, rounded=True)
    p.text(1192, 111.5, "新建项目", "msyhbd.ttc", 14, (255, 255, 255), "lm")

    # Metric cards
    metrics = [
        ("layers", (47, 128, 255), (233, 243, 255), "进行中项目", "12", "↑ 2", (22, 183, 134)),
        ("check", (22, 183, 134), (231, 248, 241), "本周已完成", "28", "↑ 12%", (22, 183, 134)),
        ("clock", (124, 92, 252), (238, 235, 255), "专注时长", "32.5 h", "↑ 8%", (124, 92, 252)),
    ]
    for i, (kind, color, tint, label, value, delta, delta_color) in enumerate(metrics):
        x = 392 + i * 300
        box = (x, 180, x + 282, 290)
        p.shadow(box, 16, 10, (28, 65, 125), 18, (0, 4))
        p.rr(box, 16, fill=(255, 255, 255), outline=(230, 237, 246), width=1)
        draw_metric_icon(p, kind, (x + 18, 208, x + 64, 254), color, tint)
        p.text(x + 80, 212, label, "msyh.ttc", 12.5, (124, 140, 162), "lm")
        p.text(x + 79, 247, value, "segoeuib.ttf", 28, (25, 40, 62), "lm")
        p.text(x + 264, 211, delta, "msyh.ttc", 11.5, delta_color, "rm")

    # Weekly focus card
    lx0, ly0, lx1, ly1 = 392, 316, 932, 832
    p.shadow((lx0, ly0, lx1, ly1), 18, 14, (28, 65, 125), 20, (0, 6))
    p.rr((lx0, ly0, lx1, ly1), 18, fill=(255, 255, 255), outline=(230, 237, 246), width=1)
    p.text(416, 346, "本周重点", "msyhbd.ttc", 18, (26, 42, 64), "lm")
    p.rr((518, 334, 564, 358), 12, fill=(233, 243, 255))
    p.text(541, 345.5, "4 项", "msyh.ttc", 11.5, (47, 128, 255), "mm")
    p.text(908, 346, "查看全部  →", "msyh.ttc", 12.5, (47, 128, 255), "rm")

    tasks = [
        ("完成台前调度交互优化", 100, (22, 183, 134), "设计评审 · 已交付", "done"),
        ("整理 v1.2.11 发布说明", 100, (22, 183, 134), "发布准备 · 已完成", "done"),
        ("搭建数据看板原型", 68, (47, 128, 255), "产品研发 · 进行中", "doing"),
        ("准备团队分享：窗口效率", 24, (245, 158, 11), "团队分享 · 计划周五", "todo"),
    ]
    row_y = 390
    for title, pct, color, meta, state in tasks:
        cx, cy = 434, row_y + 12
        if state == "done":
            p.ellipse((cx - 11, cy - 11, cx + 11, cy + 11), fill=color)
            p.line([(cx - 5, cy + 0.2), (cx - 1.3, cy + 4), (cx + 5.5, cy - 4)], (255, 255, 255), 2.0, rounded=True)
        elif state == "doing":
            p.ellipse((cx - 11, cy - 11, cx + 11, cy + 11), fill=(234, 243, 255), outline=color, width=1.8)
            p.ellipse((cx - 4, cy - 4, cx + 4, cy + 4), fill=color)
        else:
            p.ellipse((cx - 11, cy - 11, cx + 11, cy + 11), outline=(203, 214, 229), width=1.6)
        p.text(462, row_y + 12, title, "msyh.ttc", 15.5, (35, 50, 73), "lm")
        p.text(908, row_y + 12, f"{pct}%", "segoeuib.ttf", 13, color, "rm")
        p.rr((462, row_y + 30, 908, row_y + 36), 3, fill=(237, 242, 249))
        if pct > 0:
            p.rr((462, row_y + 30, 462 + 446 * pct / 100.0, row_y + 36), 3, fill=color)
        p.text(462, row_y + 52, meta, "msyh.ttc", 11.5, (139, 154, 176), "lm")
        row_y += 90

    p.line([(416, 766), (908, 766)], (237, 242, 249), 1.0)
    p.text(416, 789, "本周完成 2 / 4 项重点", "msyh.ttc", 12.5, (123, 140, 163), "lm")
    p.text(908, 789, "完成率 50%", "msyh.ttc", 12.5, (22, 164, 124), "rm")

    # Right column: focus trend chart
    rx0, ry0, rx1, ry1 = 952, 316, 1274, 568
    p.shadow((rx0, ry0, rx1, ry1), 18, 14, (28, 65, 125), 20, (0, 6))
    p.rr((rx0, ry0, rx1, ry1), 18, fill=(255, 255, 255), outline=(230, 237, 246), width=1)
    p.text(976, 342, "专注趋势", "msyhbd.ttc", 17, (26, 42, 64), "lm")
    p.text(976, 367, "最近 7 天 · 每日专注时长", "msyh.ttc", 11.5, (139, 154, 176), "lm")
    p.rr((1196, 331, 1250, 355), 12, fill=(241, 246, 252))
    p.text(1223, 342.5, "本周", "msyh.ttc", 11.5, (88, 107, 133), "mm")

    data = [4.0, 5.0, 4.5, 6.0, 5.5, 4.2, 3.3]
    chart_x0, chart_x1 = 986, 1240
    chart_top, chart_bottom = 398, 516
    max_val = 6.5
    for frac in (0.0, 0.33, 0.66, 1.0):
        gy = chart_bottom - (chart_bottom - chart_top) * frac
        p.line([(chart_x0, gy), (chart_x1, gy)], (238, 243, 250), 1.0)
    coords = []
    for i, val in enumerate(data):
        xx = chart_x0 + i * (chart_x1 - chart_x0) / (len(data) - 1)
        yy = chart_bottom - (val / max_val) * (chart_bottom - chart_top)
        coords.append((xx, yy))
    area = [(chart_x0, chart_bottom)] + coords + [(chart_x1, chart_bottom)]
    p.polygon(area, (227, 240, 255))
    p.line(coords, (47, 128, 255), 2.8, rounded=True)
    for xx, yy in coords:
        p.ellipse((xx - 3.4, yy - 3.4, xx + 3.4, yy + 3.4), fill=(255, 255, 255), outline=(47, 128, 255), width=1.8)
    peak = coords[3]
    p.rr((peak[0] - 25, 378, peak[0] + 25, 401), 8, fill=(31, 45, 70))
    p.polygon([(peak[0] - 4, 400), (peak[0] + 4, 400), (peak[0], 406)], (31, 45, 70))
    p.text(peak[0], 389, "6.0h", "segoeuib.ttf", 11, (255, 255, 255), "mm")
    for i, label in enumerate(("一", "二", "三", "四", "五", "六", "日")):
        p.text(coords[i][0], 539, label, "msyh.ttc", 11, (147, 162, 182), "mm")

    # Right column: today's schedule
    bx0, by0, bx1, by1 = 952, 582, 1274, 832
    p.shadow((bx0, by0, bx1, by1), 18, 14, (28, 65, 125), 20, (0, 6))
    p.rr((bx0, by0, bx1, by1), 18, fill=(255, 255, 255), outline=(230, 237, 246), width=1)
    p.text(976, 608, "今日安排", "msyhbd.ttc", 17, (26, 42, 64), "lm")
    p.text(1250, 608, "3 项", "msyh.ttc", 12, (47, 128, 255), "rm")
    agenda = [
        ("14:00", (47, 128, 255), "设计评审 · 台前调度", "会议室 A · 45 分钟"),
        ("16:30", (245, 158, 11), "项目周会", "线上会议 · 30 分钟"),
        ("18:00", (22, 183, 134), "整理今日工作日志", "个人日程 · 20 分钟"),
    ]
    ay = 648
    for time_text, color, title, sub in agenda:
        p.rr((976, ay - 13, 980, ay + 26), 2, fill=color)
        p.text(994, ay, time_text, "segoeuib.ttf", 12.5, color, "lm")
        p.text(1054, ay, title, "msyh.ttc", 13.5, (37, 52, 74), "lm")
        p.text(1054, ay + 20, sub, "msyh.ttc", 11, (143, 157, 178), "lm")
        ay += 56

    mask = Image.new("L", (RW, RH), 0)
    ImageDraw.Draw(mask).rounded_rectangle([px(wx0), px(wy0), px(wx1), px(wy1)], radius=px(16), fill=255)
    canvas.paste(win, (0, 0), mask)


THUMB_W, THUMB_H = 210.0, 117.5


def local_thumb(bg):
    return Image.new("RGBA", (int(round(THUMB_W * SS)), int(round(THUMB_H * SS))), bg)


def code_line(p: Painter, x: float, baseline: float, parts):
    for color, text_value in parts:
        p.text(x, baseline, text_value, "consola.ttf", 5.9, color, "ls")
        x += p.text_width(text_value, "consola.ttf", 5.9)


def thumb_code():
    img = local_thumb((13, 17, 23, 255))
    p = Painter(img)
    p.rect((0, 0, THUMB_W, 13), fill=(22, 27, 36))
    for i, c in enumerate(((255, 95, 86), (255, 189, 46), (39, 201, 63))):
        p.ellipse((7 + i * 7, 4.3, 11.4 + i * 7, 8.7), fill=c)
    p.rr((50, 2.5, 117, 12.5), 3, fill=(13, 17, 23))
    p.rr((57, 5.5, 72, 8), 1, fill=(117, 161, 255))
    p.rr((77, 5.5, 103, 8), 1, fill=(89, 100, 118))
    p.rect((0, 13, 34, THUMB_H), fill=(17, 22, 31))
    p.rect((33.5, 13, 34.5, THUMB_H), fill=(32, 39, 52))
    file_colors = [(100, 181, 246), (140, 152, 170), (106, 153, 104), (100, 181, 246), (230, 180, 100)]
    y = 21
    for i in range(8):
        indent = 5 + (i % 3) * 3
        col = (201, 209, 217) if i == 1 else (89, 99, 116)
        if i == 1:
            p.rr((1.5, y - 4, 32.5, y + 4), 2, fill=(26, 40, 61))
        p.rect((indent, y - 1, indent + 2.2, y + 1), fill=file_colors[i % len(file_colors)])
        p.rr((indent + 4.5, y - 0.9, indent + 17 + (i % 3) * 3.5, y + 0.9), 0.9, fill=col)
        y += 10.2
    p.rect((34, 13, THUMB_W, THUMB_H), fill=(13, 17, 23))
    p.rect((34, 47, THUMB_W, 57.5), fill=(19, 27, 39))
    p.rr((180, 21, 207, 108), 1.5, fill=(16, 22, 31))
    rng = np.random.default_rng(7)
    my = 24
    while my < 104:
        width = float(rng.integers(6, 20))
        p.rr((184, my, 184 + width, my + 1.1), 0.5, fill=tuple(int(v) for v in rng.integers(55, 110, 3)) + (90,))
        my += 3.2

    purple = (197, 134, 192)
    blue = (86, 156, 214)
    yellow = (220, 220, 170)
    orange = (206, 145, 120)
    gray = (212, 212, 212)
    green = (106, 153, 85)
    white = (230, 237, 243)
    lines = [
        [(blue, "import "), (gray, "{ "), (yellow, "stage"), (gray, " } "), (blue, "from "), (orange, '"./core"'), (gray, ";")],
        [],
        [(blue, "export function "), (yellow, "openPanel"), (gray, "() {")],
        [(gray, "  const "), (blue, "wins"), (gray, " = "), (yellow, "scanWindows"), (gray, "();")],
        [(gray, "  const "), (blue, "ranked"), (gray, " = "), (yellow, "rankByUsage"), (gray, "(wins);")],
        [(gray, "  return "), (yellow, "stage"), (gray, ".render({")],
        [(gray, "    edge: "), (orange, '"right"'), (gray, ",")],
        [(gray, "    cards: ranked."), (yellow, "slice"), (gray, "("), (orange, "0"), (gray, ", "), (orange, "5"), (gray, "),")],
        [(gray, "  });")],
        [(gray, "}")],
    ]
    baseline = 21.5
    for i, parts in enumerate(lines):
        p.text(38.5, baseline, str(i + 1), "consola.ttf", 5.3, (74, 85, 104), "rs")
        code_line(p, 44, baseline, parts)
        baseline += 8.25
    p.text(39, 111, "main  •  UTF-8", "consola.ttf", 4.9, (104, 127, 160), "ls")
    p.ellipse((191, 107, 195, 111), fill=(63, 185, 80))
    return img


def thumb_design():
    img = local_thumb((248, 243, 255, 255))
    p = Painter(img)
    p.rect((0, 0, THUMB_W, 13), fill=(255, 255, 255))
    for i, c in enumerate(((255, 95, 86), (255, 189, 46), (39, 201, 63))):
        p.ellipse((7 + i * 7, 4.3, 11.4 + i * 7, 8.7), fill=c)
    p.text(104, 7, "设计稿 · 台前调度", "msyh.ttc", 6.2, (126, 111, 154), "mm")
    p.rect((0, 13, 27, THUMB_H), fill=(45, 31, 68))
    for i, active in enumerate((True, False, False, False, False)):
        yy = 23 + i * 16
        col = (255, 255, 255) if active else (139, 120, 172)
        if active:
            p.rr((4, yy - 5, 23, yy + 5), 2, fill=(92, 66, 134))
        p.rr((10, yy - 2.2, 17, yy + 2.2), 1, outline=col, width=0.9)

    p.rr((38, 21, 180, 110), 6, fill=(255, 255, 255), outline=(232, 224, 245), width=0.8)
    p.text(45, 29.5, "首页设计", "msyhbd.ttc", 5.8, (62, 49, 88), "lm")
    p.rr((146, 25.5, 174, 34), 4.2, fill=(124, 92, 252))
    p.text(160, 29.8, "预览", "msyh.ttc", 4.2, (255, 255, 255), "mm")
    p.rr((45, 39, 173, 78), 5, fill=(93, 110, 250))
    p.ellipse((128, 43, 166, 81), fill=(119, 143, 255))
    p.ellipse((52, 50, 70, 68), fill=(255, 255, 255))
    p.polygon([(57, 59), (63, 53), (66, 59), (70, 55), (70, 64), (57, 64)], (93, 110, 250))
    p.rr((80, 49, 134, 54), 2.5, fill=(255, 255, 255))
    p.rr((80, 59, 120, 61.5), 1.2, fill=(216, 225, 255))
    p.rr((80, 64.5, 109, 67), 1.2, fill=(187, 203, 255))
    cards = [((255, 240, 247), (232, 79, 142)), ((237, 245, 255), (47, 128, 255)), ((235, 250, 244), (22, 183, 134))]
    cx = 45
    for bg_col, accent in cards:
        p.rr((cx, 84, cx + 40, 105), 4, fill=bg_col)
        p.ellipse((cx + 6, 88, cx + 14, 96), fill=accent)
        p.rr((cx + 6, 99, cx + 30, 101), 1, fill=tuple(min(255, c + 120) for c in accent))
        cx += 43.5

    p.rr((187, 21, 206, 110), 5, fill=(255, 255, 255), outline=(232, 224, 245), width=0.8)
    for i, c in enumerate(((84, 100, 245), (236, 95, 163), (251, 191, 36), (52, 211, 153), (167, 139, 250))):
        p.ellipse((192, 28 + i * 14, 201, 37 + i * 14), fill=c)
    p.rr((191, 100, 203, 104), 2, fill=(225, 220, 240))
    return img


def thumb_data():
    img = local_thumb((246, 252, 248, 255))
    p = Painter(img)
    p.rect((0, 0, THUMB_W, 14), fill=(255, 255, 255))
    p.ellipse((8, 4, 14, 10), fill=(22, 183, 134))
    p.rr((19, 5.5, 48, 8.5), 1.5, fill=(62, 88, 80))
    p.rr((160, 4.5, 199, 10.5), 3, fill=(232, 247, 240))
    p.text(179.5, 7.6, "2026 周报", "msyh.ttc", 4.6, (35, 148, 112), "mm")
    p.line([(0, 14), (THUMB_W, 14)], (224, 240, 232), 0.8)

    p.rr((6, 20, 122, 111), 4, fill=(255, 255, 255), outline=(216, 236, 225), width=0.8)
    p.rr((10, 24, 118, 35), 2.5, fill=(207, 244, 228))
    for i in range(4):
        p.rr((14 + i * 26, 27.5, 28 + i * 26, 30), 1.2, fill=(48, 145, 111))
    row_y = 41
    for r in range(6):
        if r % 2 == 0:
            p.rect((10, row_y - 4.5, 118, row_y + 4.5), fill=(249, 253, 251))
        for c in range(4):
            w = [10, 15, 11, 14][(r + c) % 4]
            col = [(133, 154, 146), (94, 120, 111), (71, 99, 89), (35, 160, 119)][c]
            p.rr((14 + c * 26, row_y - 1.2, 14 + c * 26 + w, row_y + 1.2), 1, fill=col)
        row_y += 12

    p.rr((128, 20, 204, 111), 5, fill=(255, 255, 255), outline=(216, 236, 225), width=0.8)
    p.text(135, 28, "完成趋势", "msyhbd.ttc", 5.8, (53, 79, 70), "lm")
    p.rr((136, 35, 166, 37), 1, fill=(212, 230, 222))
    base = 101
    for gy in (57, 72, 87):
        p.line([(135, gy), (197, gy)], (237, 246, 241), 0.7)
    bar_values = [22, 31, 27, 41, 48]
    bar_colors = [(60, 211, 165), (60, 211, 165), (22, 183, 134), (47, 128, 255), (22, 183, 134)]
    for i, h in enumerate(bar_values):
        x = 139 + i * 11.5
        p.rr((x, base - h, x + 7, base), 2.2, fill=bar_colors[i])
        if i == 4:
            p.ellipse((x - 0.5, base - h - 3.5, x + 7.5, base - h + 4.5), fill=(22, 183, 134))
            p.ellipse((x + 1.8, base - h - 1.2, x + 5.2, base - h + 2.2), fill=(255, 255, 255))
    p.text(135, 106, "周一  周二  周三  周四  周五", "msyh.ttc", 4.3, (146, 170, 160), "lm")
    return img


def thumb_browser():
    img = local_thumb((247, 251, 255, 255))
    p = Painter(img)
    p.rect((0, 0, THUMB_W, 16), fill=(232, 242, 255))
    p.rr((6, 2, 78, 15), 3.5, fill=(255, 255, 255))
    p.ellipse((11, 6, 16, 11), fill=(47, 128, 255))
    p.rr((20, 7, 65, 9.8), 1.4, fill=(151, 172, 199))
    p.rr((82, 4, 100, 12), 3.5, fill=(219, 234, 252))
    p.rr((104, 4, 188, 12), 3.5, fill=(243, 248, 255))
    p.ellipse((109, 6.8, 113.5, 11.3), fill=(22, 183, 134))
    p.rr((117, 8, 170, 10), 1, fill=(168, 185, 207))
    p.ellipse((194, 6, 198, 10), fill=(151, 172, 199))

    p.rect((0, 16, 48, THUMB_H), fill=(239, 246, 255))
    p.rr((8, 25, 38, 31), 3, fill=(47, 128, 255))
    for i in range(5):
        yy = 43 + i * 12
        if i == 0:
            p.rect((0, yy - 5, 2, yy + 5), fill=(47, 128, 255))
        p.rr((11, yy - 1, 34 - (i % 2) * 5, yy + 1), 1, fill=(154, 178, 210) if i else (47, 128, 255))

    p.rect((48, 16, 210, 117.5), fill=(255, 255, 255))
    p.rr((58, 24, 112, 30), 3, fill=(219, 235, 255))
    p.text(85, 27.2, "项目文档 / 快速开始", "msyh.ttc", 4.5, (47, 114, 220), "mm")
    p.rr((58, 38, 174, 78), 6, fill=(232, 242, 255))
    p.rr((66, 47, 132, 52), 2.5, fill=(32, 77, 148))
    p.rr((66, 57, 146, 60), 1.5, fill=(126, 161, 210))
    p.rr((66, 64, 114, 67), 1.5, fill=(147, 178, 221))
    p.rr((66, 70, 100, 74), 2, fill=(47, 128, 255))
    p.ellipse((150, 45, 168, 63), fill=(255, 255, 255))
    p.line([(154, 54), (158, 50), (162, 54), (165, 51)], (47, 128, 255), 1.3, rounded=True)
    p.rect((58, 86, 60, 106), fill=(47, 128, 255))
    p.rr((66, 87, 150, 91), 2, fill=(55, 75, 103))
    p.rr((66, 96, 194, 99), 1.5, fill=(186, 199, 218))
    p.rr((66, 103, 180, 106), 1.5, fill=(200, 211, 226))
    p.rr((58, 111, 145, 114), 1.5, fill=(210, 220, 233))
    return img


def thumb_terminal():
    img = local_thumb((8, 13, 23, 255))
    p = Painter(img)
    p.rect((0, 0, THUMB_W, 14), fill=(20, 27, 40))
    for i, c in enumerate(((255, 95, 86), (255, 189, 46), (39, 201, 63))):
        p.ellipse((7 + i * 7, 4.5, 11.4 + i * 7, 8.9), fill=c)
    p.text(105, 7.5, "终端 · 构建日志", "msyh.ttc", 5.4, (130, 146, 172), "mm")
    green = (74, 222, 128)
    cyan = (103, 232, 249)
    gray = (203, 213, 225)
    muted = (100, 116, 139)
    yellow = (250, 204, 21)
    lines = [
        (20.5, [(green, "$ "), (gray, "npm run build")]),
        (32.0, [(cyan, "→ "), (gray, "compiling modules...")]),
        (43.5, [(green, "✓ "), (gray, "assets optimized"), (muted, "   1.8s")]),
        (55.0, [(green, "✓ "), (gray, "bundle size"), (muted, "      212 KB")]),
        (66.5, [(green, "✓ "), (gray, "tests passed"), (muted, "      48 / 48")]),
        (78.0, [(green, "✓ "), (gray, "build completed in 2.4s")]),
        (90.0, [(green, "$ "), (yellow, "▍")]),
    ]
    for baseline, parts in lines:
        x = 8
        for color, text_value in parts:
            p.text(x, baseline, text_value, "consola.ttf", 6.0, color, "ls")
            x += p.text_width(text_value, "consola.ttf", 6.0)
    return img


def draw_card_icon(p: Painter, kind: str, x: float, y: float, size: float = 20.0):
    radius = size * 0.27
    if kind == "code":
        p.rr((x, y, x + size, y + size), radius, fill=(37, 99, 235))
        p.text(x + size / 2, y + size / 2 - 0.4, "</>", "consolab.ttf", 7.2, (255, 255, 255), "mm")
    elif kind == "design":
        p.rr((x, y, x + size, y + size), radius, fill=(229, 72, 140))
        cx, cy = x + size / 2, y + size / 2
        p.polygon([(cx, cy - 5.8), (cx + 5.8, cy), (cx, cy + 5.8), (cx - 5.8, cy)], fill=(255, 255, 255))
        p.polygon([(cx, cy - 2.8), (cx + 2.8, cy), (cx, cy + 2.8), (cx - 2.8, cy)], fill=(229, 72, 140))
    elif kind == "data":
        p.rr((x, y, x + size, y + size), radius, fill=(22, 183, 134))
        base = y + size - 5
        p.rr((x + 4.2, base - 4, x + 6.8, base), 1.2, fill=(255, 255, 255))
        p.rr((x + 8.6, base - 7.5, x + 11.2, base), 1.2, fill=(255, 255, 255))
        p.rr((x + 13.0, base - 10.5, x + 15.6, base), 1.2, fill=(255, 255, 255))
    elif kind == "browser":
        p.rr((x, y, x + size, y + size), radius, fill=(47, 128, 255))
        cx, cy = x + size / 2, y + size / 2
        p.ellipse((cx - 5.4, cy - 5.4, cx + 5.4, cy + 5.4), outline=(255, 255, 255), width=1.35)
        p.line([(cx - 5.2, cy), (cx + 5.2, cy)], (255, 255, 255), 1.1)
        p.ellipse((cx - 2.6, cy - 5.4, cx + 2.6, cy + 5.4), outline=(255, 255, 255), width=1.0)
    else:
        p.rr((x, y, x + size, y + size), radius, fill=(15, 23, 42), outline=(71, 85, 105), width=0.9)
        p.text(x + size / 2, y + size / 2 - 0.3, ">_", "consolab.ttf", 7.5, (255, 255, 255), "mm")


def ellipsize(p: Painter, value: str, font_name: str, size: float, max_width: float) -> str:
    if p.text_width(value, font_name, size) <= max_width:
        return value
    while len(value) > 1 and p.text_width(value + "…", font_name, size) > max_width:
        value = value[:-1]
    return value + "…"


def draw_overlay(canvas: Image.Image):
    layer = Image.new("RGBA", (RW, RH), (0, 0, 0, 0))
    p = Painter(layer)
    scale = 1.25
    panel_x = W - int(round(192 * scale))
    panel_w = W - panel_x
    p.rect((panel_x, 0, W, H), fill=(24, 28, 37))

    def S(v):
        return v * scale

    marker_x = panel_x + S(13)
    marker_y = (S(46) - S(16)) / 2
    p.rr((marker_x, marker_y, marker_x + S(3), marker_y + S(16)), S(2), fill=(78, 155, 255))
    p.text(panel_x + S(23), S(46) / 2 - S(1), "窗口", "msyhbd.ttc", S(14.5), (234, 240, 250), "lm")
    p.text(panel_x + S(23) + S(48), S(46) / 2 + S(1), "5+", "msyh.ttc", S(11.5), (143, 156, 178), "lm")
    p.line([(panel_x + S(10), S(46)), (panel_x + panel_w - S(10), S(46))], (34, 42, 56), S(1))

    card_w = S(192 - 16)
    card_h = S(131)
    gap = S(7)
    pad = S(4)
    margin = S(8)
    list_top = S(46 + 2)
    card_x = panel_x + margin
    thumb_w = card_w - pad * 2
    thumb_h = S(94)
    titles = [
        ("code", "工作台 · 代码编辑器", thumb_code()),
    ]
    second = [
        ("design", "设计稿 · 台前调度", thumb_design()),
        ("data", "数据看板 · 周报", thumb_data()),
        ("browser", "项目文档 · 浏览器", thumb_browser()),
        ("terminal", "终端 · 构建日志", thumb_terminal()),
    ]
    cards = titles + second

    for index, (kind, title, thumb) in enumerate(cards):
        y = list_top + index * (card_h + gap)
        p.rr((card_x, y, card_x + card_w, y + card_h), S(8), fill=(36, 42, 54))
        tx = card_x + pad
        ty = y + pad
        layer.paste(thumb, (px(tx), px(ty)))
        edge_col = (255, 255, 255, 20)
        length = S(8)
        p.line([(tx, ty), (tx + length, ty)], edge_col, 1)
        p.line([(tx, ty), (tx, ty + length)], edge_col, 1)
        p.line([(tx + thumb_w - 1, ty + thumb_h - 1), (tx + thumb_w - 1 - length, ty + thumb_h - 1)], edge_col, 1)
        p.line([(tx + thumb_w - 1, ty + thumb_h - 1), (tx + thumb_w - 1, ty + thumb_h - 1 - length)], edge_col, 1)

        title_top = ty + thumb_h + S(2)
        title_h = y + card_h - title_top
        icon_size = S(16)
        icon_x = card_x + S(9)
        icon_y = title_top + (title_h - icon_size) / 2
        draw_card_icon(p, kind, icon_x, icon_y, icon_size)
        text_x = icon_x + icon_size + S(6)
        max_text_w = y + card_h - title_top
        max_text_w = card_x + card_w - text_x - S(8)
        title_text = ellipsize(p, title, "msyh.ttc", S(12.2), max_text_w)
        p.text(text_x, title_top + title_h / 2, title_text, "msyh.ttc", S(12.2), (214, 222, 236), "lm")

    r, g, b, a = layer.split()
    a = a.point(lambda value: int(round(value * 0.86)))
    layer.putalpha(a)
    canvas.alpha_composite(layer)


def main():
    canvas = build_wallpaper()
    draw_main_window(canvas)
    draw_overlay(canvas)
    final = canvas.convert("RGB").resize((W, H), Image.Resampling.LANCZOS)
    OUT.parent.mkdir(parents=True, exist_ok=True)
    final.save(OUT, "PNG", optimize=True)
    print(f"Wrote {OUT} ({final.size[0]}x{final.size[1]}, {OUT.stat().st_size} bytes)")


if __name__ == "__main__":
    main()
