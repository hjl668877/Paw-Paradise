# Paw Paradise · 爪子乐园

[简体中文](README.md) · English

Paw Paradise brings a little parade of animals to your Windows desktop. They follow your cursor in single file, react to clicks and scrolling, and take a nap when you stop moving. Switch the whole team between 2D and 3D whenever you like.

[Download the portable Windows app](https://github.com/hjl668877/Paw-Paradise-Cursor/releases/latest) · [MIT License](LICENSE)

![2D and 3D animation comparison: a dachshund leads the team after a bone-shaped cursor](docs/demo.gif)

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

## Build from source

On Windows, run `src\build.cmd`. It uses the system .NET Framework C# compiler and writes `PawParadise.exe` to the `src` directory. No third-party libraries are required.

The project was inspired by [CatCursor](https://play.catcursor.space/#play). The animals and cursors are drawn by the project’s own code.

## License

The source code is available under the [MIT License](LICENSE). You can use, modify, and distribute it, including commercially, as long as you retain the copyright and license notices when distributing it. See `LICENSE` for the full terms. The social account QR codes and platform logos below are outside the scope of this license.

## Follow the creator

Find **小棵AI设计不打烊** on Xiaohongshu and Douyin. Scan each code with the matching app, or search by account ID.

| Xiaohongshu | Douyin |
|:---:|:---:|
| <a href="docs/accounts/xiaohongshu-qr.png"><img src="docs/accounts/xiaohongshu-qr.png" width="236" alt="Xiaohongshu QR code for 小棵AI设计不打烊"></a> | <a href="docs/accounts/douyin-qr.png"><img src="docs/accounts/douyin-qr.png" width="236" alt="Douyin QR code for 小棵AI设计不打烊"></a> |
| ID: `1437093882` | ID: `96248718650` |
