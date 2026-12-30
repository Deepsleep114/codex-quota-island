# 参与开发 · Contributing

[简体中文首页](README.md) · [English README](README.en.md) · [Issues](https://github.com/Deepsleep114/codex-quota-island/issues/new/choose)

## 反馈问题 · Reporting a bug

请注明 Windows、Node.js 和 Codex 的版本，选择的显示模式，以及最短复现步骤。截图请先遮挡账号、用量、对话、目录和通知。请勿上传登录文件、会话日志或完整接口响应。

Include your Windows, Node.js and Codex versions, the display mode and a short reproduction. Redact accounts, usage, conversations, paths and notifications. Never attach credentials, session logs or full API responses.

## 构建与自检 · Build and check

在 Windows 11 x64 上用 Node.js 22 或更高版本。从仓库根目录运行，无需安装 npm 依赖。

Use Node.js 22+ on Windows 11 x64. Run these commands from the repository root. No npm dependencies are needed.

```powershell
node bin/quota-island.mjs self-check
node --test --test-concurrency=1 test/quota.test.mjs test/quota-bridge.test.mjs
node test/quota/native.mjs
```

这些检查使用模拟数据。最后一条会在临时目录构建便携包，校验清单并测试 Windows 窗口。需要保留构建产物时，运行 `Build.cmd`，或指定一个尚不存在的目录。

These checks use fixtures. The native check builds a temporary package, verifies its manifest and exercises the Windows controls. For a build you can keep, use `Build.cmd` or choose a fresh output directory.

```powershell
node src/quota/windows/build.mjs .\dist\quota
```

## 代码入口 · Code map

| 模块 / Area | 入口 / Source |
| --- | --- |
| 账号与额度 / Account and limits | [reader.mjs](src/quota/reader.mjs) · [model.mjs](src/quota/model.mjs) |
| 本机用量 / Local activity | [local-usage.mjs](src/daemon/local-usage.mjs) |
| 顶栏 / Title bar | [trigger.js](src/quota/ui/trigger.js) · [desktop.mjs](src/quota/desktop.mjs) |
| 玻璃窗口与周线 / Window and weekly charts | [GlassWindow.cs](src/quota/windows/GlassWindow.cs) · [TokenChart.cs](src/quota/windows/TokenChart.cs) |
| 本机历史 / History | [journal.mjs](src/quota/journal.mjs) |

提交前请确认只包含相关改动，保留第三方许可，并在 PR 里说明做了哪些测试。界面改动使用模拟数据展示。

Keep changes focused, preserve third-party notices and list what you tested in your pull request. Use synthetic data for UI examples.
