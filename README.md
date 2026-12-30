# Codex 额度岛

**简体中文** · [English](README.en.md)　｜　[下载源码 ZIP](https://github.com/Deepsleep114/codex-quota-island/archive/refs/heads/main.zip) · [使用说明](src/quota/windows/启动说明.txt) · [反馈问题](https://github.com/Deepsleep114/codex-quota-island/issues/new/choose)

在 Windows 上查看 **Codex 剩余额度和重置时间**，按天或按周对比主副号的 Token 用量。

![左侧是剩余额度、重置时间和三小时曲线，右侧是连续八周的 Token 用量](docs/images/overview.png)

*同一面板的两个视图，使用模拟数据。实际显示的额度周期由 Codex 返回。*

## 快速开始

准备好 Windows 11 x64、[Node.js 22 或更高版本](https://nodejs.org/) 和商店版 Codex。请先在 Codex 中登录 ChatGPT 账号。构建后仍需保留 Node.js。

1. [下载源码](https://github.com/Deepsleep114/codex-quota-island/archive/refs/heads/main.zip)，完整解压后双击 **`Build.cmd`**。无需运行 `npm install`。
2. 打开生成的 **`dist\quota\启动额度岛.exe`**。移动程序时请保留整个文件夹，包括里面的 `app`。
3. 按下表选择入口，点 **启动额度岛**。首次读取可能需要约一分钟。

<table>
<tr><th width="50%">独立桌面悬浮窗</th><th width="50%">WCE 顶栏按钮</th></tr>
<tr>
<td><img src="docs/images/floating.png" alt="可拖动的双账号额度胶囊"></td>
<td><img src="docs/images/titlebar.png" alt="WCE 三角按钮左侧的每日 Token 数"></td>
</tr>
<tr>
<td valign="top"><strong>没有安装 WCE，选这个。</strong> 勾选「改用独立桌面悬浮窗」。拖动胶囊调整位置，悬停预览，单击固定。</td>
<td valign="top">使用 <a href="https://github.com/Deepsleep114/prism-glow">Wallpaper Codex Engine</a> 时，先打开 <strong>Codex (Prism)</strong>，保留默认选项。点击三角图标左侧的 <strong>Tokens</strong> 展开面板。</td>
</tr>
</table>

顶栏模式可按 `Alt + Shift + Q` 开关面板。两种模式都可以按 `Esc` 收起。要停用，右键系统托盘图标，选 **停止并退出**。无需关闭 Codex。

## 读懂曲线

- **剩余额度**只取官方读数。选择 3 小时、24 小时或 7 天，回看本机观察到的变化。重置、断线或采样间隔过长时，曲线会断开。
- **Token 使用量**按周一至周日展示。点日期两侧的箭头翻周，点「周趋势」比较八周。每个点下方的 `4/7` 表示该周只有四天数据。缺失日期不补零。
- **主号与副号**分别统计，切换查看对象不会切换登录。顶栏始终显示主号最近一个有数据的统计日，悬停可看日期、来源和精确值。

**Token 数和额度百分比不能直接换算。** 切换统计来源只影响 Token 数，剩余额度和重置时间仍来自官方。

## 数据与隐私

默认只查主号，通过 Codex 自带的 CLI 读取官方统计。额度岛不会发送模型任务、购买额度或使用重置权益。以下选项默认关闭。

| 选项 | 启用后的行为 |
| --- | --- |
| B 副号 | 在 Windows 用户目录下，主号使用 `.codex`，副号读取已单独登录的 `CodexProfiles\B\home`。 |
| 本机统计 | 扫描会话和归档日志，只解析用量记录。按响应去重后汇总输入与输出，以本机时区划分日期。若不同账号用过同一目录，可能计入其他账号的历史用量。 |
| 额度历史 | 在本机保存最多 7 天的数值记录。文件未加密，取消勾选不会删除旧记录，可从托盘清空。 |
| 彩边折射 | 仅在玻璃窗口可见时，在本机读取其覆盖区域的像素，不保存、不上传。截图或录屏可能看不到该窗口，右键可关闭采样。 |

<details>
<summary><b>常见问题</b></summary>

**只有周额度，为什么没有 5 小时额度？**

接口提供哪个周期就显示哪个周期。首次采样只有一个点，后续读数会逐渐形成曲线。

**为什么顶栏显示 `— Tokens`？**

可能还在初始化，或官方暂未返回有效日统计。可以打开「Token 使用量」切到「本机」。官方与本机的统计范围和日期可能不同，两者不会相加。

**启动后找不到窗口？**

双击托盘图标查看状态。默认顶栏模式需要通过 Codex (Prism) 启动。没有 WCE 时，请先退出额度岛，再勾选独立悬浮窗。已有悬浮窗可以通过托盘移回屏幕右上方。

**重新构建会覆盖旧版吗？**

`Build.cmd` 会依次使用 `quota`、`quota-1`、`quota-2` 等新目录。请在构建完成后查看终端显示的路径。

</details>

## 开发与反馈

[构建与测试](CONTRIBUTING.md) · [报告问题](https://github.com/Deepsleep114/codex-quota-island/issues/new/choose) · [GPL-3.0-only](LICENSE) · [第三方许可](THIRD_PARTY_NOTICES.md)

基于 [Wallpaper Codex Engine](https://github.com/Deepsleep114/prism-glow) 独立开发，使用 [Token Monitor](https://github.com/Javis603/token-monitor) 的 Windows 背景组件和[青音液态玻璃](https://github.com/Qyin24/qyin-liquid-glass)的 Web 组件。本项目为非官方工具，与 OpenAI 无隶属关系。
