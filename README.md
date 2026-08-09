# Tavern Master - Elite Employee（精英员工）Mod

本 mod 全程使用 [OpenCode](https://opencode.ai/) + [DeepSeek V4 Flash](https://deepseek.com/) 进行开发。

让游戏《Tavern Master》中**所有生成的员工（含招聘列表）自动变为精英员工**：9 级、全属性满点、金色精英标记，并附带一个额外实用特质。

## 功能

招聘弹窗中出现的所有候选员工（服务员 / 调酒师 / 厨师 / 科学家 / 酿酒工）都会被精英化：

| 员工类型 | 额外特质 |
|---|---|
| 服务员 | CleaningMood（清洁心情） |
| 调酒师 | LowerMoodDrop（心情下降减缓） |
| 厨师 | NoSpeedLossWhenCarry（负重不掉速） |
| 科学家 | DoubleExperience（双倍经验） |
| 酿酒工 | NoSpeedLossWhenCarry（负重不掉速） |

精英化效果与游戏内任务奖励的精英员工（约 100+ 任务分领取的精英服务员）完全一致：
- 等级直接拉满至 **9 级**（满级）
- 所有属性点 `Points = MaxPoints`（全满）
- 金色精英标记（`IsGold = true`）
- 薪资同步为 9 级标准薪资

> 说明：任务奖励的精英员工、老存档迁移时重新生成的员工也会一并被精英化（无副作用）。

## 安装

1. 安装 [BepInEx 5.4.23.3 (x64)](https://github.com/BepInEx/BepInEx/releases/tag/v5.4.23.3)：
   - 下载 `BepInEx_win_x64_5.4.23.3.zip`
   - 解压到游戏根目录（`SteamLibrary\steamapps\common\Tavern Master\`）
   - 首次启动游戏一次，生成 `BepInEx\` 目录结构
2. 将 `TavernMasterEliteEmployee.dll` 放入游戏目录下的 `BepInEx\plugins\`
3. 启动游戏，确认 `BepInEx\LogOutput.log` 中出现：
   ```
   Loading [Elite Employee 1.0.0]
   ```

## 卸载

删除 `BepInEx\plugins\TavernMasterEliteEmployee.dll` 即可（已雇佣的精英员工不受影响）。

## 从源码构建

环境要求：.NET SDK（任意较新版本）

```powershell
dotnet build TavernMasterEliteEmployee\TavernMasterEliteEmployee.csproj -c Release
```

产物：`TavernMasterEliteEmployee\bin\Release\TavernMasterEliteEmployee.dll`

### 项目引用

`TavernMasterEliteEmployee.csproj` 通过绝对路径引用游戏 DLL，如游戏不在默认位置，请修改：

- `<HintPath>` 中的 `Assembly-CSharp.dll`、`UnityEngine*.dll`（游戏 `Tavern Master_Data\Managed\` 下）
- `BepInEx.dll`、`0Harmony.dll`（游戏目录 `BepInEx\core\` 下）

## 实现原理

通过 [Harmony](https://github.com/BepInEx/HarmonyX) 对 `StaffUtil` 的 5 个员工生成方法打 Postfix Patch：

```
GenerateNewWaitress / GenerateNewBartender / GenerateNewChef
GenerateNewScientist / GenerateNewBreweryWorker
```

Postfix 将生成结果（`StaffInfo`）强制设为：`IsGold = true`、`Level = 9`、全属性 `Points = MaxPoints`，并按类型附加一个额外特质（去重）。

> 兼容性备注：BepInEx 5.4.23.3 内置的 HarmonyX 2.9 对 `PatchAll()` 特性式解析存在兼容问题（静默失败），因此插件改用显式 `harmony.Patch(AccessTools.Method(...))` 方式挂载，日志中会打印 `Manually patched: ...` 确认。

## 兼容性

- 游戏版本：Unity 2022.3.54（Mono 后端）
- 依赖：BepInEx 5.4.23.3+、HarmonyX（随 BepInEx 内置）
- 已实测：招聘列表、刷新、聘用全流程生效

## 已知限制

- 精英员工薪资为 9 级标准薪资（比普通员工高），请确认前期资金足够
- 不影响已雇佣的普通员工（如需转换现有员工可后续扩展）
