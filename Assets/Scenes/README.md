# Scenes

Unity Editor 安装完成后，创建第一个场景：

推荐方式：

1. 等 Unity 完成首次导入。
2. 点击菜单 `Cultivation Game/Build World Scene`。
3. 点击菜单 `Cultivation Game/Build Boot Scene`。
4. 打开生成的 `Assets/Scenes/Boot.unity`。
5. 运行场景，从首页进入 `World`，验证天南大地图、越国地图、小地图移动和交互点。

旧版数值按钮 Demo 仍可通过菜单 `Cultivation Game/Build Demo Scene` 生成，用于回归 Domain 层修炼、突破、入境、探索、撤离、重置。

手动方式：

1. 新建场景 `Demo.unity`。
2. 创建空对象 `GameRoot`。
3. 挂载 `DemoFlowController`。
4. 创建 Canvas，添加文本区和按钮区。
5. 在 Canvas 或独立空对象上挂载 `MinimalHudController`。
6. 将 `DemoFlowController`、TMP 文本和按钮拖入 `MinimalHudController` 对应字段。
7. 按钮建议依次命名为：
   - `CultivateButton`
   - `BreakthroughButton`
   - `StartExpeditionButton`
   - `ExploreButton`
   - `ExtractButton`
   - `ResetButton`
8. 也可以通过 Inspector 右上角 Context Menu 依次执行：
   - `Flow/1 Tick Cultivation`
   - `Flow/3 Start Expedition`
   - `Flow/4 Explore`
   - `Flow/5 Extract`
9. 确认 Console 输出、HUD 文本和 Runtime Snapshot 字段变化。

第一版 HUD 使用 `MinimalHudController` 调用 `DemoFlowController` 的公开方法。
