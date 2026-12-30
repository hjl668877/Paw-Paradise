# 动物小队 Duo · PawParade Duo

一款 Windows 桌面鼠标跟随工具。选几只动物组成小队，它们会排队跟着鼠标跑，响应点击和滚轮，闲下来还会打盹。整支队伍可以随时在平面和 3D 画风之间切换。

[下载 Windows 免安装版](https://github.com/hjl668877/PawParade-Duo/releases/latest)

![平面和 3D 画风对比：腊肠狗带队追着骨头光标跑](docs/demo.gif)

## 使用方法

1. 在 Release 的 **Assets** 中下载 `PawParade-Duo.exe`，双击运行。适用于 Windows 10 / 11，需要 .NET Framework 4.8。
2. 在面板顶部切换 **平面 / 3D**。点击动物卡片加入队伍，在「跟随顺序」一行拖动头像换位。最前面的动物离鼠标最近。
3. 在「鼠标光标」一行选择样式。试试看让超长腊肠狗当队长，再换上骨头光标。

支持 1–8 只动物同时跟随：狮子兔、安哥拉兔、道奇兔、垂耳兔、卡皮巴拉、小仓鼠、白鸭和腊肠狗。光标可选默认、胡萝卜、橘子、树叶、瓜子和骨头。队伍、画风、光标、大小和速度会自动保存。

点「收起到托盘」可以在桌面继续使用。按 `Ctrl + Alt + F9` 暂停或继续，或右键托盘图标操作。选「默认」、暂停或正常退出时，会恢复启用前的系统箭头。文本光标和窗口缩放指针保留各自的样式。

如果旧版正在运行，请先从旧版托盘菜单退出。Release 也提供独立 `.cur` 光标包；程序本身已经内置光标。

[查看 3D 设置面板](docs/settings-3d.png) · [查看平面设置面板](docs/settings-2d.png)

## 从源码构建

在 Windows 上运行 `src\build.cmd`。脚本使用系统 .NET Framework 的 C# 编译器，将 `PawParade-Duo.exe` 生成到 `src` 目录。无需下载第三方库。

项目想法受 [CatCursor](https://play.catcursor.space/#play) 启发。动物造型与光标由本项目代码绘制。
