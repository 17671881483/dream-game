# 实施计划

## 当前阶段

目标：基于当前 World 场景骨架，推进到“韩立筑基期剧情体验版”的可玩产品。最终方向为星露谷物语式小地图交互、鬼谷八荒式俯视角实时战斗、搜打撤副本和修仙养成。

## 已完成

- Unity Hub 已安装。
- Unity `6000.0.78f1` 已安装。
- macOS Build Support 和 Windows Build Support 已安装。
- Unity 项目目录已建立。
- 需求文档已完成。
- Domain 层已实现：
  - 角色与基础资源
  - 修炼
  - 突破
  - 自动战斗占位
  - 秘境探索
  - 撤离结算
- Infrastructure 层已实现本地 JSON 存档。
- Presentation 层已提供 `GameBootstrap` 和 `DemoFlowController`。
- 已提供 `MinimalHudController` 和一键生成 Demo 场景的 Editor 菜单。
- `Assets/Scenes/Demo.unity` 已生成。
- EditMode 测试已通过：8/8。
- 主菜单原型方向已确认：`山门晨雾`。
- 已新增 `MainMenuController` 和 `BootSceneBuilder`，并已生成 `Assets/Scenes/Boot.unity`。
- 已新增 `World` 场景骨架：天南大地图、越国地图、青牛镇、洞府、太南谷外围。
- 已新增可玩产品文档：`docs/playable-product-design-hanli-foundation.md`。
- 已完成 V0.2 可玩骨架第一批能力：
  - 韩立剧情模式默认存档。
  - 时间段、精力与睡觉存档。
  - 任务日志与主线旗标。
  - 青牛镇 3 个 NPC 交互。
  - 洞府药田、丹房、床、仓库。
  - 太南谷多个探索资源点。
- EditMode 测试已通过：12/12。

## 下一步任务

1. 新增七玄门地图与主线入口。
2. 将 NPC 对话、任务、地点文案迁移到 JSON 配置。
3. 增加正式任务追踪 UI，而不是只用弹窗显示任务日志。
4. 完成“获得长春功”的剧情节点和战斗入口教学。
5. 设计鬼谷八荒式实时战斗纵切：战斗场景、玩家控制器、技能、敌人、弹道、伤害与结算回接。
6. 扩展太南谷市集，加入交易与筑基材料线索。
7. 为睡觉存档、任务推进和 NPC 对话补更多测试。

## 验收点

- macOS 本机可打开项目。
- `DemoFlowController` 的短流程可在 Editor 中跑通。
- 本地存档文件可生成并在重启 Editor 后读取。
- EditMode 测试通过，当前基线为 12/12。
- 最小 UI 能点击完成修炼、入境、探索、撤离。
- 从新游戏进入青牛镇后，玩家能完成一日循环：对话、修炼、探索、回洞府、睡觉存档。
