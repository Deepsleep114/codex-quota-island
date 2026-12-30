# Codex 额度岛

在 Windows 上查看 Codex 剩余额度、重置时间和每周 Token 用量。可以独立悬浮，也可以放在 [Wallpaper Codex Engine](https://github.com/Deepsleep114/prism-glow) 的三角按钮旁。

## 快速开始

需要 Windows 11 x64、Node.js 22 或以上版本和已登录的商店版 Codex。在项目目录运行

```powershell
node src/quota/windows/build.mjs .\dist\quota
```

打开 `dist\quota\启动额度岛.exe`。没有安装 WCE 时，勾选「改用独立桌面悬浮窗」。

默认使用官方统计。本机用量统计和彩边折射均可选，分别读取本机日志中的用量记录和可见弹窗下方的像素。

[使用说明](src/quota/windows/启动说明.txt) · [GPL-3.0](LICENSE) · [第三方许可](THIRD_PARTY_NOTICES.md)
