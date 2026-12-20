# STS2Mod-计算下注

> 把《杀戮尖塔 2》静默猎手的「计算下注」整卡替换为《杀戮尖塔 1》同名卡。
> Replaces The Silent's "Calculated Gamble" card in Slay the Spire 2 with its Slay the Spire 1 counterpart.

- 当前版本：**1.0**
- 游戏版本：default 0.107.1 / public beta 0.110.x / 0.111.0（未改码，逆向比对通过）
- 仓库：<https://github.com/Rim-World/STS2Mod-Replace-STS2-CalculatedGamble-with-STS1>
- 许可：MITNC-1.0（MIT + No Claude，见 [LICENSE](LICENSE)；源码内另有同一许可副本 `9.SRC/CalculatedGambleReplacementMod/LICENSE`）

## 功能

- **升级效果**：原版升级获得「保留」、打出仍消耗；本 mod 改为 STS1 的「升级后不再消耗」。
- **卡名与描述**：15 个语言目录，文本取自 STS1 原文（去掉尾部 Exhaust 句，消耗徽记由关键词渲染）。
- **卡图**：替换为 STS1 原版立绘，pck 优先、DLL 内嵌 PNG 兜底。
- **存档**：直接修改原卡模型，不新增卡牌；开启即替换历史记录中的卡牌，关闭即恢复。

## 兼容性

- 单 DLL 通吃 107 / 110：两版 `CalculatedGamble` 反编译逐字一致。
- 0.111.0：`CalculatedGamble` 与相关 API 未变，无需改码；新增的 `ind`（印尼语）语言目录**尚未补齐**。
- 不保证与盗版、修改版、移动版、老旧版本或冷门次级 mod 的兼容性。

## 安装

1. 构建产物为 `CalculatedGambleReplacementMod.dll` + `.pck` + `.json` 三件套。
2. 放入游戏目录 `mods/CalculatedGambleReplacementMod/`。
3. 启动游戏，日志出现 `CalculatedGambleReplacementMod: Harmony patches applied` 即生效。

## 构建

```powershell
cd 9.SRC\CalculatedGambleReplacementMod
pwsh .\build.ps1
```

`build.ps1` 会依次执行：`dotnet build -c Debug` → Godot headless 导入 →
`--export-pack "Windows Desktop"` → 拷贝 dll/pdb/json 到游戏 `mods/` 目录。
依赖本机 `sts2.dll`、`0Harmony.dll` 与 Godot 4.5.1 mono（路径在 `*.csproj` / `build.ps1` 顶部）。

## 目录结构

```
1.ADR/          决策记录（ADR.md 索引）
2.PLANS/        施工计划（PLANS.md 索引）
3.DOCS/         知识与取证（DOCS.md 索引）
4.SDD/          软件设计（SDD.md 索引）
5.ChangeLog/    版本日志分片（ChangeLog.md 索引）
9.SRC/          源码（Godot + C# 工程）
10.OUTPUT/      构建产物与发布包（output.md 索引，不入库）
PRIVACY/        机密信息（不入库）
TMP/            临时与过程文件（TMP.md 索引，不入库）
TOOLS/          工具与自写脚本（TOOLS.md 索引）
description/    创意工坊文案（中/英）
pics/           封面与素材图
```

## 文档索引

- 决策：[1.ADR/001-整卡替换为STS1样式.md](1.ADR/001-整卡替换为STS1样式.md)
- 计划：[2.PLANS/001-G-计算下注整卡替换计划.md](2.PLANS/001-G-计算下注整卡替换计划.md)
- 取证笔记：[3.DOCS/001-T-计算下注工程取证笔记.md](3.DOCS/001-T-计算下注工程取证笔记.md)
- 设计：[4.SDD/001-总体设计.md](4.SDD/001-总体设计.md)
- 版本日志：[5.ChangeLog/001-1.0-2026-08-14.md](5.ChangeLog/001-1.0-2026-08-14.md)、[CHANGELOG.md](CHANGELOG.md)

## 致谢

本 mod 使用 Codex（桌面版）+ DeepSeek V4 Flash（0731 正式版）完成，感谢梁圣。
感谢《杀戮尖塔 2》制作组提供的 mod 支持；感谢 Baselib 文档、GitHub 项目
[jiegec/STS2RevertAnthony](https://github.com/jiegec/STS2RevertAnthony) 与同系列 STS2 替换 mod
（幻影杀手 / 回收 / 尸爆术 / 死割 / 进化）提供的源码参考。

## 许可

本项目原创代码与文档采用 [MITNC-1.0（MIT + No Claude）](https://github.com/the-shop/mitnc) 许可，许可证全文见 [LICENSE](LICENSE)。该许可基于 MIT 风格条款，排除了 Anthropic, PBC 及其关联方，并要求衍生作品保留相同的排除条款；它是源码可用许可，不是 OSI 认可的开源许可。

## 反馈

欢迎在创意工坊评论区或 GitHub Issues 提出意见与反馈。
