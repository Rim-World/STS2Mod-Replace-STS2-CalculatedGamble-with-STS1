# 构建产物与发布包索引

> 最后更新：2026-11-01
> 本目录内容不入库（`.gitignore` 已忽略，仅保留本文件）。

| 时间 | 名称 | 版本号 | 大小 | 说明 |
|---|---|---|---|---|
| 2026-11-01 | （暂无归档） | — | — | 本机构建产物由 `9.SRC/CalculatedGambleReplacementMod/build.ps1` 直接写入游戏 `mods/CalculatedGambleReplacementMod/`，未在仓库内归档 |

## 产物构成（参考）

| 文件 | 说明 |
|---|---|
| `CalculatedGambleReplacementMod.dll` | Harmony 补丁与内嵌卡图兜底 |
| `CalculatedGambleReplacementMod.pck` | 卡图、`mod_image.png`、15 语言 `cards.json` |
| `CalculatedGambleReplacementMod.json` | mod 清单（版本号与依赖声明） |
| `CalculatedGambleReplacementMod.pdb` | 调试符号（可选分发） |
