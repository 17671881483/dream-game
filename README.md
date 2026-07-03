# 修仙搜打撤 PC 独立游戏

Unity + C# 开发的 PC/Steam 修仙题材独立游戏原型。首发目标为 Windows 与 macOS，最终玩法核心是星露谷物语式小地图交互、修仙养成、鬼谷八荒式俯视角实时战斗、秘境搜打撤和境界突破。

## 当前状态

- 已完成正式需求文档：`docs/requirements.md`
- 已安装 Unity Hub
- 已安装 Unity `6000.0.78f1`、macOS Build Support、Windows Build Support
- 已搭建 Unity 项目基础目录
- 已实现第一批纯 C# Domain 逻辑：
  - 角色/资源/境界模型
  - 修炼与突破
  - 自动回合制战斗占位，用于临时验证数值、掉落和失败损失
  - 秘境探索与撤离
  - 本地存档数据模型
- 已提供 Unity 本地存档适配和 Demo 启动脚本
- 已提供最小 HUD 控制脚本和一键 Demo 场景生成菜单
- 已确认主菜单方向：`山门晨雾`
- 已新增主菜单控制器和 Boot 场景生成菜单
- 已生成 `Assets/Scenes/Demo.unity`
- 已规划并生成第一批占位像素资源目录
- 已新增 `World` 场景骨架：天南大地图、越国地图、青牛镇/洞府/太南谷可行走小地图
- 已新增 V0.2 可玩骨架：
  - 韩立剧情模式默认存档
  - 时间段、精力、睡觉存档
  - 任务日志与主线旗标
  - 青牛镇 3 个 NPC 交互
  - 洞府药田、丹房、床、仓库
  - 太南谷多个探索资源点
- EditMode 测试已通过：12/12

## 下一步

1. 用 Unity Hub 打开当前仓库目录。
2. 打开 `Assets/Scenes/Boot.unity`。
3. 运行场景，验证 `新游戏 / 读取存档 / 设置 / 离开`。
4. 从首页进入 `World` 后，验证青牛镇 NPC、任务日志、洞府药田/炼丹/睡觉存档、太南谷探索和文字自动战报占位。
5. 下一批开发进入七玄门地图、对话数据化、正式任务链，并规划鬼谷八荒式实时战斗纵切。

## 关键文档

- 需求文档：`docs/requirements.md`
- 整体执行计划：`docs/overall-production-plan.md`
- 项目规划与路线图：`docs/project-roadmap.md`
- 可玩产品文档：`docs/playable-product-design-hanli-foundation.md`
- 开发环境：`docs/development-setup.md`
- 资源规格：`docs/art-resource-spec.md`
- 讨论草案：`plan.md`

## 项目结构

```text
Assets/
  Scripts/
    Domain/          # 不依赖 UnityEngine 的核心玩法逻辑
    Infrastructure/  # Unity 存档、平台适配等
    Presentation/    # Unity 场景/UI 脚本
  StreamingAssets/
    Data/            # 初始 JSON 配置
  Tests/
    EditMode/        # Unity EditMode 测试
Packages/
ProjectSettings/
docs/
```
