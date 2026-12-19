# Mini Liquid Reservoir（小型储液库 1×2）

![Cover](preview.png)

- **GitHub 源码仓库**：https://github.com/zheng-fc/ONI-MiniLiquidReservoir

> **Powered by AI / AI 开发制作声明**：本 Mod 的代码实现、功能说明及封面图片均由 AI（人工智能）辅助设计并生成，经由人类作者审核、编译与游戏内验证。如遇任何问题或有改进建议，欢迎留言反馈。

为《缺氧》（Oxygen Not Included）新增占地仅 **1×2** 的紧凑型**小型储液库**（`MiniLiquidReservoir`），适合塞进狭窄的模块化机房、火箭舱外接管路或紧凑换热回路中作为缓冲液箱。

## 核心特性

- **紧凑占地（1×2）**：宽 1 格 × 高 2 格，精准缩放原版储液库动画与液位计显示。底格为白色进液口 + 智能自动化阈值信号输出口，顶格为绿色出液口。
- **均衡数值（1/4 原版）**：
  - **基础容量**：`1,250 kg`（精确为原版储液库 `5,000 kg` 的 **1/4**）。
  - **建造成本**：`100 kg` 金属矿石（原版 `400 kg` 的 **1/4**）。
- **菜单与科技**：位于「基地」建造菜单（紧随原版储液库之后），由「改良水管」（Improved Liquid Piping）科技同步解锁。
- **智能自动化支持**：完整保留原版智能储液库的上下限自动化阈值控制与信号输出接口。
- **与 `CustomStorageCapacity` 无缝联动**：同时启用「自定义存储容器容量」模组时，自动享受液体储库倍率扩容（如默认 5 倍下变为 `6,250 kg`）及游戏内最大容量限制滑块。
- **官方标准多语言支持（EN / ZH）**：内置英文默认文本与标准 Gettext `.po` 简体中文翻译（`translations/zh.po`），随游戏语言自动切换。

## 兼容性说明

- 兼容《缺氧》本体与所有 DLC（`supportedContent: ALL`）。
- 零外部依赖，无性能开销。
- *注意：由于新增了建筑，若未来需要卸载本 Mod，请先拆除存档中已建造的小型储液库。*

## 安装与编译

- **玩家安装**：将发行包解压至 `%USERPROFILE%\Documents\Klei\OxygenNotIncluded\mods\local\MiniLiquidReservoir\`，重启游戏并在模组列表中启用即可。
- **开发者编译**：
  ```powershell
  dotnet build MiniLiquidReservoir.csproj -c Release
  ```
  编译产物会自动部署到 `%USERPROFILE%\Documents\Klei\OxygenNotIncluded\mods\dev\MiniLiquidReservoir\`（如需指定游戏安装目录，可传入 `/p:GameManagedDir=<路径>`）。

---

## English Summary

> **Powered by AI / Code by AI**: This mod's code, documentation, and cover artwork were developed and generated with AI assistance, and reviewed/verified by the author. Feedback and bug reports are always welcome.

**Mini Liquid Reservoir** adds a compact **1×2** vertical liquid buffer tank (`MiniLiquidReservoir`) to *Oxygen Not Included*, ideal for tight modular rooms, rocket exterior plumbing, or compact thermal exchange loops.

- **1×2 Footprint**: 1 tile wide × 2 tiles tall, with accurately scaled reservoir animation and level meter. Bottom cell hosts the White Liquid Input and Smart Automation Output port; top cell hosts the Green Liquid Output.
- **Balanced 1/4 Vanilla Specs**:
  - **Base Capacity**: `1,250 kg` (exact 1/4 of the vanilla `5,000 kg` Liquid Reservoir).
  - **Construction Cost**: `100 kg` Metal Ore (1/4 of vanilla `400 kg`).
- **Build Menu & Tech**: Located in the **Base** menu right after the standard Liquid Reservoir, unlocked with **Improved Liquid Piping**.
- **Full Smart Reservoir Features**: Retains smart automation threshold sliders and logic signal output.
- **CustomStorageCapacity Compatibility**: Seamlessly scales with `CustomStorageCapacity`'s liquid reservoir multiplier and supports its in-game capacity slider.
- **Official ONI EN/ZH Localization**: Uses standard `LocString` keys with `translations/zh.po`, automatically matching your game language.
- **Standalone & Compatible**: Zero dependencies, compatible with base game and all DLCs (`supportedContent: ALL`).
