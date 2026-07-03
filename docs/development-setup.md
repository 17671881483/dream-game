# 开发环境搭建

## 当前项目状态

- 项目类型：Unity 2D PC/Steam Demo
- 首发平台：Windows + macOS
- 当前仓库已包含 Unity 项目基础结构：
  - `Assets/`
  - `Packages/`
  - `ProjectSettings/`
  - `Assets/Scripts/Domain/`
  - `Assets/Scripts/Infrastructure/`
  - `Assets/Scripts/Presentation/`
  - `Assets/Tests/EditMode/`

## 本机前置要求

当前机器已完成以下安装：

- Unity `6000.0.78f1`
- macOS Build Support
- Windows Build Support（用于 Steam Windows 包验证）

## 打开项目

1. 打开 Unity Hub。
2. 在 Unity Hub 中选择 `Add project from disk`。
3. 选择仓库根目录：`/Users/a1/code/study/修仙游戏`。
4. 使用 Unity `6000.0.78f1` 打开项目。
5. 打开 `Assets/Scenes/Demo.unity`。

## 初始验证

1. 打开 Unity Test Runner。
2. 运行 EditMode 测试。
3. 确认以下测试通过：
   - `StableCultivationGainsResources`
   - `BreakthroughConsumesResourcesAndAdvancesRealmOnSuccess`
   - `ExpeditionExtractionMovesTemporaryLootIntoInventory`
   - `CombatResolvesToAResult`

## 当前限制

- 已通过 Unity batchmode 跑通 EditMode 测试：4 个用例全部通过。
- 已生成 `Assets/Scenes/Demo.unity`。
- batchmode 生成场景时 TextMeshPro 尝试弹出资源导入窗口，headless 模式会记录图形设备提示；项目打开 GUI 后可按 Unity 提示导入 TMP Essentials。
