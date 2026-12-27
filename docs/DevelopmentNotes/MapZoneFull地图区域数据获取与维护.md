# MapZoneFull 地图区域数据获取与维护

> 记录时间：2026-12-25  
> 适用运行环境：SPT 5.0.0 / EFT 5.0.X（`SPTushonka.Server.Core` 5.0.0）  
> 目标文件：`MGModServer/res/locations/MapZoneFull.json`

## 1. 背景与用途

`LocationsServer.MGmodLocations` 会从 `Locations_` 这个位置表字典取全部地图 key，并遍历处理地图参数。开启 `BotSystem.PmcTacticalSquad` 时，代码通过：

```csharp
foreach (var zones in mapZoneFull[mapName])
```

读取该地图可用的 Bot 区域（zone）名称，过滤掉名称包含 `Snipe` 的区域后，拼接为 `BossZone` 字符串，注入 USEC / BEAR 两支 PMC 战术小队。

相关代码位置：

- `MGModServer/types/server/LocationsServer.cs`
  - 读取 `Paths.MapZoneFullJson`
  - `Exclude` 列表：`Develop`、`Hideout`、`PrivateArea`、`Suburbs`、`Terminal`、`Town`
  - 第 205 行起遍历 `Locations_.Keys`
  - 第 269 行 `mapZoneFull[mapName]`：地图 key 不存在时抛出 `KeyNotFoundException`
- `MGModServer/types/models/Paths/Paths.cs`
  - `MapZoneFullJson`：`FileName = "MapZoneFull.json"`，`Path = "./res/locations"`

因此 `MapZoneFull.json` 的 **key 必须与 SPT 5.0 `LocationTable` 的字典 key 一致**；只要 `Locations_.Keys` 中新增地图，而 JSON 中缺少对应 key，就会在进入服务端启动流程时崩溃。

## 2. 数据来源与路径

### 2.1 SPT 地图数据库

每张地图的原始数据位于 SPT 安装目录下：

```text
<SPT 根目录>/SPT_Data/database/locations/<地图目录>/base.json
```

本机实际使用路径：

```text
E:\Game\EFT5.0.X\SPT_Runtime\SPT_Data\database\locations\<地图目录>\base.json
```

地图目录名与 `LocationTable` 的地图 key 并不总是机械同名单复数，例如：

- `Factory4Day` → `factory4_day`
- `RezervBase` → `rezervbase`
- `TarkovStreets` → `tarkovstreets`
- `TerminalUi` → `terminal_ui`

完整映射见第 3 节表格。

### 2.2 地图 key 的来源

地图 key 来源于 `SPTushonka.Server.Core` 5.0.0 的：

```text
SPTarkov.Server.Core.Models.Spt.Tables.LocationTable
```

其 `GetDictionary()` 通过反射收集类型中所有 `Location` 类型的属性，键为 C# 属性名（例如 `Factory4Day`、`Lighthouse2`、`TerminalUi`）；属性的 `[JsonPropertyName("...")]` 对应数据库里的目录名（例如 `factory4_day`、`lighthouse2`、`terminal_ui`）。

本机 DLL 路径：

```text
%USERPROFILE%\.nuget\packages\sptushonka.server.core\5.0.0\lib\net10.0\SPTarkov.Server.Core.dll
```

如需在 SPT 升级后重新确认全量 key，可用 ILSpy 命令行查看 `LocationTable`：

```powershell
ilspycmd -t "SPTarkov.Server.Core.Models.Spt.Tables.LocationTable" `
  "$env:USERPROFILE\.nuget\packages\sptushonka.server.core\5.0.0\lib\net10.0\SPTarkov.Server.Core.dll"
```

> 若后续升级了 `SPTushonka.Server.Core` 版本，包路径中的 `5.0.0` 需相应替换。

## 3. 当前全量地图 key 与数量

截至 2026-12-25，`MapZoneFull.json` 共包含 **26 个地图 key、244 个 zone 条目**。

| 地图 key | `base.json` 目录 | zone 数量 | `LocationsServer` 是否处理 |
|---|---|---:|---|
| `Bigmap` | `bigmap` | 17 | 处理 |
| `Develop` | `develop` | 1 | 排除 |
| `Factory4Day` | `factory4_day` | 1 | 处理 |
| `Factory4Night` | `factory4_night` | 1 | 处理 |
| `Hideout` | `hideout` | 0 | 排除 |
| `Interchange` | `interchange` | 12 | 处理 |
| `Laboratory` | `laboratory` | 8 | 处理 |
| `Lighthouse` | `lighthouse` | 16 | 处理 |
| `Lighthouse2` | `lighthouse2` | 7 | 处理 |
| `PrivateArea` | `privatearea` | 0 | 排除 |
| `RezervBase` | `rezervbase` | 7 | 处理 |
| `Shoreline` | `shoreline` | 22 | 处理 |
| `Suburbs` | `suburbs` | 0 | 排除 |
| `TarkovStreets` | `tarkovstreets` | 21 | 处理 |
| `Labyrinth` | `labyrinth` | 1 | 处理 |
| `Terminal` | `terminal` | 35 | 排除 |
| `TerminalUi` | `terminal_ui` | 35 | 处理 |
| `Town` | `town` | 0 | 排除 |
| `Woods` | `woods` | 13 | 处理 |
| `Sandbox` | `sandbox` | 3 | 处理 |
| `SandboxStart` | `sandbox_start` | 5 | 处理 |
| `SandboxHigh` | `sandbox_high` | 3 | 处理 |
| `Icebreaker` | `icebreaker` | 19 | 处理 |
| `LaboratoryDark` | `laboratory_dark` | 8 | 处理 |
| `FactoryEvent` | `factory_event` | 1 | 处理 |
| `LaboratoryEvent` | `laboratory_event` | 8 | 处理 |

> 注意：`LocationsServer.Exclude` 目前没有排除 `TerminalUi`，所以即使 `Terminal` 被排除，`TerminalUi` 仍然必须有对应 key；否则遍历时同样会触发 `KeyNotFoundException`。

## 4. 提取方法

对每张地图的 `base.json` 读取以下字段，提取 zone 名称：

| 字段 | 含义 | 用法 |
|---|---|---|
| `SpawnPointParams[].BotZoneName` | 普通 Bot / 出生点所属区域 | 主来源 |
| `BossLocationSpawn[].BossZone` | Boss / 小队刷新区域；可能含逗号分隔多个值 | 补充 |
| `OpenZones` | 地图开放给 AI 的区域，逗号分隔字符串 | 补充（有例外） |
| `waves[].SpawnPoints` | 波次刷怪区域，通常逗号分隔 | 补充（有例外） |

处理规则：

1. 将逗号分隔字符串拆分为单个 zone 名称，去掉空白项（`BossZone` 中重复出现的区域也在此步去重）；
2. 以 `SpawnPointParams[].BotZoneName` 为主集合；
3. 并入 `BossLocationSpawn[].BossZone`；
4. 一般情况下再并入 `OpenZones` 和 `waves[].SpawnPoints`；
5. 去重后按不区分大小写的字典序排序输出；
6. 写入 `MapZoneFull.json` 时，同时保留 `Hideout`、`PrivateArea`、`Suburbs`、`Town` 等被代码排除的 key，便于未来启用或排查。

> 提取的是 **ZoneName 字符串**（例如 `ZoneCustoms`、`Zone_Chalet`），不是数字 ID；`LocationsServer` 最终写入 `BossLocationSpawn.BossZone` 的正是这些名称。

## 5. 特殊地图与数据异常处理

这些规则是本次补全时针对 SPT 5.0 实际数据做的判断，后续游戏更新时应重新核对。

### 5.1 `Icebreaker`

`icebreaker/base.json` 的 `OpenZones` 和 `waves[].SpawnPoints` 仍残留 Interchange 风格的区域（例如 `ZoneCenter`、`ZoneGoshan`、`ZoneIDEA` 等），与本图的 `SpawnPointParams[].BotZoneName` / `BossLocationSpawn[].BossZone` 不一致。

因此 **`Icebreaker` 不并入 `OpenZones` / `waves[].SpawnPoints`**，只采用其实际出现的：

- 19 个 `SpawnPointParams[].BotZoneName`：`BotZoneBack`、`BotZoneEngineCenter`、`BotZoneEngineHide`、`BotZoneFront`、`BotZoneFront2`、`BotZoneInside_t4`、`BotZoneKitchen`、`BotZoneKorr_t2`、`BotZoneKorrDown1`、`BotZoneMash_t1`、`BotZoneOutside_t3`、`BotZoneRoom_Eng`、`BotZoneRoom_Eng2`、`BotZoneRooms`、`BotZoneRoomsFour`、`BotZoneRoomsThird`、`BotZoneRoomsThirdKitchen`、`BotZoneStern`、`BotZoneSternTop`。

### 5.2 `Lighthouse2`

`lighthouse2/base.json` 是一条遗留/禁用数据：

- `Name` 仍为 `Lighthouse`；
- `Enabled = false`，`BotMax = 0`，`BotMaxPvE = 0`；
- `Scene` 指向 `maps/lighthouse_preset.bundle`；
- 但 `BossLocationSpawn`、`OpenZones` 和出口使用的是 Reserve 风格数据；
- `SpawnPointParams[].BotZoneName` 中只出现了 5 次 `Zone_villе`，末尾为西里尔字母 `е`（U+0435），与 Lighthouse 正常拼写 `Zone_Village` 不同，属于笔误值。

本次处理：

- 忽略 `Zone_villе` 笔误值；
- 使用其 `BossLocationSpawn[].BossZone` 与 `OpenZones` 中的 7 个 Reserve 风格区域：
  - `ZoneBarrack`
  - `ZoneBunkerStorage`
  - `ZonePTOR1`
  - `ZonePTOR2`
  - `ZoneRailStrorage`
  - `ZoneSubCommand`
  - `ZoneSubStorage`

该地图当前被游戏禁用，这份列表主要用于避免遍历时缺少 `Lighthouse2` key 导致崩溃；如果未来游戏启用该地图，需要重新确认实际场景里的有效 zone。

### 5.3 `Lighthouse`

当前 SPT 5.0 数据中：

- 旧版 `MapZoneFull.json` 的 `Zone_RoofBeach`、`Zone_RoofContainers`、`Zone_RoofRocks` 已不再出现于 `base.json`，本次按当前数据移除；
- `BossLocationSpawn[].BossZone` 使用 `Zone_Helicopter`，而 `SpawnPointParams[].BotZoneName` / `waves[].SpawnPoints` 使用 `Zone_Hellicopter`，两者拼写不同；
- 为保证所有出现过的 zone 都能被覆盖，当前列表同时保留 `Zone_Helicopter` 和 `Zone_Hellicopter`。

### 5.4 Snipe 区域

`LocationsServer` 拼接小队区域时会执行：

```csharp
if (zones.Contains("Snipe")) continue;
```

因此 `Sandbox`、`SandboxHigh`、`Bigmap`、`Shoreline`、`TarkovStreets`、`Lighthouse`、`Terminal` 等地图中名称含 `Snipe` 的区域仍保留在 `MapZoneFull.json` 中（作为完整数据），但不会进入 PMC 战术小队的 `BossZone` 字符串。

## 6. 可复现提取脚本（只读检查，不直接写文件）

下面脚本输出的是 JSON 文本，不会覆盖目标文件。路径按实际 SPT 安装位置调整。

```python
import json
from pathlib import Path

# 按 SPT 5.0 LocationTable 的属性顺序
KEY_DIRS = {
    "Bigmap": "bigmap",
    "Develop": "develop",
    "Factory4Day": "factory4_day",
    "Factory4Night": "factory4_night",
    "Hideout": "hideout",
    "Interchange": "interchange",
    "Laboratory": "laboratory",
    "Lighthouse": "lighthouse",
    "Lighthouse2": "lighthouse2",
    "PrivateArea": "privatearea",
    "RezervBase": "rezervbase",
    "Shoreline": "shoreline",
    "Suburbs": "suburbs",
    "TarkovStreets": "tarkovstreets",
    "Labyrinth": "labyrinth",
    "Terminal": "terminal",
    "TerminalUi": "terminal_ui",
    "Town": "town",
    "Woods": "woods",
    "Sandbox": "sandbox",
    "SandboxStart": "sandbox_start",
    "SandboxHigh": "sandbox_high",
    "Icebreaker": "icebreaker",
    "LaboratoryDark": "laboratory_dark",
    "FactoryEvent": "factory_event",
    "LaboratoryEvent": "laboratory_event",
}

BASE_DIR = Path(
    r"E:\Game\EFT5.0.X\SPT_Runtime\SPT_Data\database\locations"
)


def split_zones(value):
    """拆分逗号/分号分隔的 zone 字符串或字符串数组。"""
    if isinstance(value, str):
        return [
            z.strip()
            for z in value.replace(";", ",").split(",")
            if z.strip()
        ]
    if isinstance(value, list):
        result = []
        for item in value:
            result.extend(split_zones(item))
        return result
    return []


def collect_map_zones(key: str, data: dict) -> list[str]:
    spawn = set()
    boss = set()
    open_zones = set()
    wave_zones = set()

    for sp in data.get("SpawnPointParams") or []:
        if isinstance(sp, dict):
            spawn.update(split_zones(sp.get("BotZoneName")))

    for boss_spawn in data.get("BossLocationSpawn") or []:
        if isinstance(boss_spawn, dict):
            boss.update(split_zones(boss_spawn.get("BossZone")))

    open_zones.update(split_zones(data.get("OpenZones")))

    for wave in data.get("waves") or []:
        if isinstance(wave, dict):
            wave_zones.update(split_zones(wave.get("SpawnPoints")))

    zones = set(spawn) | boss

    # Icebreaker 的 OpenZones/waves 是旧 Interchange 残留数据，不并入
    if key != "Icebreaker":
        zones |= open_zones | wave_zones

    # Lighthouse2 为禁用遗留数据；忽略 SpawnPointParams 中的西里尔笔误 Zone_villе，
    # 使用其 BossLocationSpawn / OpenZones 中的 Reserve 风格区域
    if key == "Lighthouse2":
        zones = (boss | open_zones) - spawn

    return sorted(zones, key=lambda s: (s.lower(), s))


result = {}
for key, directory in KEY_DIRS.items():
    base_file = BASE_DIR / directory / "base.json"
    data = json.loads(base_file.read_text(encoding="utf-8-sig"))
    result[key] = collect_map_zones(key, data)

print(json.dumps(result, ensure_ascii=False, indent=4))
```

## 7. 写入前校验建议

每次更新后至少检查以下项目：

1. **JSON 可解析**：用 `json.load` 或 `ConvertFrom-Json` 读取无异常；
2. **地图 key 齐全**：`LocationTable` 的全部 key 都出现在 `MapZoneFull.json`；
3. **非排除地图非空**：除 `Develop`、`Hideout`、`PrivateArea`、`Suburbs`、`Terminal`、`Town` 外，每张地图的 zone 列表不为空；
4. **无重复项**：每张地图的 zone 列表无重复（建议比较 `len(v) == len(set(v))`）；
5. **拼写核对**：特别注意 `Zone_Helicopter` / `Zone_Hellicopter`、`ZoneRailStrorage`（游戏原始拼写就是 `Strorage`）、以及 `Zone_villе` 中的西里尔字符，避免无意中“修正”游戏原值导致对不上。

本次写入后的校验结果：

```text
keys = 26
zones = 244
non-excluded maps covered = 20 / 20
duplicate zones = none
JSON parse = OK
```

## 8. 本次维护范围与部署说明

- 只更新了源码目录下：`MGModServer/res/locations/MapZoneFull.json`。
- 没有直接修改 `Build/SPT_Runtime/user/mods/MGMod/res/locations/MapZoneFull.json`。
- 后续按正常流程重新编译 MGModServer 并部署后，由构建/部署流程把源文件带到运行时目录；不要只改 `Build` 下的副本来回退。
- 如果后续 SPT / EFT 更新：
  1. 更新 `SPT_Data/database/locations` 数据；
  2. 重新核对 `LocationTable` 是否新增/改名/删除地图 key；
  3. 按第 4、5 节规则重新提取并比较差异；
  4. 对新增的异常地图（如被禁用的遗留地图、跨地图残留数据）单独记录处理决定；
  5. 运行第 7 节校验后再提交。
