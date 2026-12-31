# Paw Paradise · 爪子乐园

[简体中文](README.md) · English

Paw Paradise brings a little parade of animals to your Windows desktop. They follow your cursor in single file, react to clicks and scrolling, and take a nap when you stop moving. Switch the whole team between 2D and 3D whenever you like.

[Download the portable Windows app](https://github.com/hjl668877/Paw-Paradise-Cursor/releases/latest) · [MIT License](LICENSE)

![2D and 3D animation comparison: a dachshund leads the team after a bone-shaped cursor](docs/demo.gif)

## Long-term progression: Companion journal

Long-term progression is included in the **v1.4.0** release.

Open **陪伴手册** (Companion journal) from Settings or the tray menu to see each pet's time together, level, and rewards. Select a pet and choose **只让它跟随** (Follow solo) to spend time with just that pet.

Each pet on the team earns one point per minute, up to 120 points per local calendar day. Active time is still recorded after the daily cap, and progress carries over to the next day without a streak requirement. The clock stops when you pause, lock the screen, put the computer to sleep, quit, or remain inactive for five minutes.

| Current level | Points to the next level | Days at 120 points per day |
|:---|---:|---:|
| Lv.1–5 | 360 | 3 |
| Lv.6–10 | 480 | 4 |
| Lv.11–15 | 600 | 5 |
| Lv.16–20 | 720 | 6 |

The cost per level goes up by 120 points every five levels, and **there is no final level**. A pet starting at Lv.1 can reach Lv.50 in 365 days at 120 points per day. Every fifth level earns a numbered medal.

Hearts, daisies, crowns, and rainbows unlock at levels 2, 3, 5, and 8, respectively. You can preview locked effects in the journal. Turn on **点击互动** (Click effects) to see them on the desktop.

Progress is saved locally and shared across 2D and 3D. Saves from the v1.3.0 preview carry over. The first import from v1.2.0 keeps time together, earned levels, and unlocked or equipped effects. Points toward the next level restart at zero, and the old save file stays intact.

[![Example progress and a medal for a lop-eared rabbit](docs/companions.png)](docs/companions.png)

## Settings

| 3D | 2D |
|:---:|:---:|
| [![Paw Paradise settings in 3D mode](docs/settings-3d.png)](docs/settings-3d.png) | [![Paw Paradise settings in 2D mode](docs/settings-2d.png)](docs/settings-2d.png) |

Click either screenshot to see it full size. The app interface is in Simplified Chinese; the quick-start steps below show the labels to look for.

## Quick start

1. Download `PawParadise.exe` from the **Assets** section of the [latest release](https://github.com/hjl668877/Paw-Paradise-Cursor/releases/latest), then double-click to run. It requires Windows 10 or 11 with .NET Framework 4.8.
2. Choose **平面** (2D) or **3D** at the top of the settings panel. Click an animal to add it, then drag its portrait in **跟随顺序** (Follow order) to reorder the team. The first animal walks closest to the cursor.
3. Pick a cursor under **鼠标光标** (Mouse cursor). Try putting the extra-long dachshund at the front and choosing the bone.

You can have one to eight animals at once: a lionhead rabbit, an Angora rabbit, a Dutch rabbit, a lop-eared rabbit, a capybara, a hamster, a white duck, and a dachshund. Cursor choices include the default arrow, a carrot, a mandarin, a leaf, a sunflower seed, and a bone. Your team, art style, cursor, size, and speed are saved automatically.

Click **收起到托盘** (Minimize to tray) to keep the animals on your desktop. Press `Ctrl + Alt + F9` to pause or resume, or right-click the tray icon. Choosing **默认** (Default), pausing, or quitting restores your previous system arrow. Text-editing and window-resize cursors keep their usual shapes.

If an older version is running, quit it from its tray menu first. The release also includes a standalone `.cur` pack for use outside Paw Paradise; all six cursor options are already available in the app.

## Check for updates

Click **检查更新** (Check for updates) at the bottom of Settings or in the tray menu. The window shows your installed version and the published GitHub version. If a newer version is available, click **前往下载** (Download) to open its release page. Download `PawParadise.exe`, quit the running copy, then launch the new file. Settings and companion saves stay on your device.

## Build from source

On Windows, run `src\build.cmd`. It uses the system .NET Framework C# compiler and writes `PawParadise.exe` to the `src` directory. No third-party libraries are required.

The project was inspired by [CatCursor](https://play.catcursor.space/#play). The animals and cursors are drawn by the project’s own code.

Original creator: @Big Lee on Xiaohongshu (ID: `233606072`).

## License

The source code is available under the [MIT License](LICENSE). You can use, modify, and distribute it, including commercially, as long as you retain the copyright and license notices when distributing it. See `LICENSE` for the full terms. The social account QR codes and platform logos below are outside the scope of this license.

## Social accounts

Find **小棵AI设计不打烊** on Xiaohongshu and Douyin. Scan each code with the matching app, or search by account ID.

| Xiaohongshu | Douyin |
|:---:|:---:|
| <a href="docs/accounts/xiaohongshu-qr.png"><img src="docs/accounts/xiaohongshu-qr.png" width="236" alt="Xiaohongshu QR code for 小棵AI设计不打烊"></a> | <a href="docs/accounts/douyin-qr.png"><img src="docs/accounts/douyin-qr.png" width="236" alt="Douyin QR code for 小棵AI设计不打烊"></a> |
| ID: `1437093882` | ID: `96248718650` |
