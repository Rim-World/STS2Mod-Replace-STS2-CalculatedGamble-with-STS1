# 更新日志

本文件记录本项目所有重要变更。
格式参考 [Keep a Changelog](https://keepachangelog.com/zh-CN/1.1.0/)，版本号遵循语义化版本。
详细的分版本施工记录（含开发人员反馈、失败教训与提交编号）见 `5.ChangeLog/`。

## [1.0] - 2026-08-14

### 新增

- 升级效果替换：`CalculatedGamble.OnUpgrade` 由「获得保留」改为「不再消耗」（Prefix 整体替换）。
- 卡名与卡面描述替换为《杀戮尖塔 1》原文，覆盖 15 个语言目录（deu/eng/esp/fra/ita/jpn/kor/pol/ptb/rus/spa/tha/tur/zhs/zht）。
- 卡图替换为 STS1 原版立绘（1000×760 与 250×190 两档）。
- mod 清单 `CalculatedGambleReplacementMod.json`、Godot 工程、`build.ps1` 构建链与创意工坊图标。

### 变更

- 描述改为 STS1 原文并去掉尾部 Exhaust 句：消耗徽记由关键词渲染，避免文本与徽记重复。
- 文案键改用模组专属前缀 `RE_CALCULATED_GAMBLE.*`，避免与第三方 mod 键冲突。

### 修复

- 移除开发期引入的 RitsuLib 实时开关；`ModConfig.IsReplaceEnabled` 恒为 `true`。

### 已知问题

- 0.111.0 新增 `ind`（印尼语）语言目录缺失，印尼语环境会因 `RE_*` 键缺失抛 `LocException`。

## 未发布

### 变更

- 仓库整理：源码移入 `9.SRC/`，文档按 AGENTS.md 规范重新编号并补全 `4.SDD`、`5.ChangeLog`、`10.OUTPUT`、`PRIVACY`、`TMP`、`TOOLS` 骨架。未改动任何代码。（提交 `7121a19`）
