# 厨具与烹饪设备 XML 接口

包级内容识别参见 [`PACKAGE_XML_zh.md`](PACKAGE_XML_zh.md)；本接口只声明具体建筑的厨具能力与特点。

第三方模组可以在自己的 `ThingDef` 上声明该建筑能够承担哪些料理厨具，以及它提供的烹饪特点。此接口不需要编写 C#，也不需要引用 `CuisineStory.API.dll`；只需将 Cuisine Story 声明为硬依赖并添加 XML 扩展。

Cuisine Story 只读取这些声明并建立设备链接。它不会复制、删除或改写第三方工作台的 `recipes`、`RecipeDef.recipeUsers` 或已有账单。设备自带的加工配方仍由原模组定义；玩家链接该实体设备后，加工备菜系统读取这些原生配方，并把新增账单提交给该设备本身。

## About.xml 依赖

```xml
<modDependencies>
  <li>
    <packageId>rimdream.rimcuisine</packageId>
    <displayName>Cuisine Story</displayName>
  </li>
</modDependencies>
<loadAfter>
  <li>rimdream.rimcuisine</li>
</loadAfter>
```

## 最小声明

将扩展直接放进烹饪设备的 `ThingDef.modExtensions`：

```xml
<modExtensions>
  <li Class="RimDreamCuisine.CuisineEquipmentExtension">
    <cookwareKeys>
      <li>oven</li>
    </cookwareKeys>
  </li>
</modExtensions>
```

同一建筑可以声明多个能力：

```xml
<cookwareKeys>
  <li>pan</li>
  <li>grill</li>
</cookwareKeys>
```

支持的稳定能力键：

| 键 | 界面厨具 | 典型用途 |
|---|---|---|
| `pan` | 平底锅 | 煎、炒、锅气料理 |
| `pot` | 汤锅 | 炖、煮、汤品 |
| `steamer` | 蒸笼 | 蒸制 |
| `grill` | 烤架 | 烧烤、明火烤制 |
| `oven` | 烤箱 | 烘焙、焗烤 |
| `board` | 搅拌碗 | 冷食、拌制、切配 |

键区分大小写，建议始终使用上表中的小写形式。未知键会被忽略。显式声明存在时，以 XML 声明为准，不再依赖建筑名称关键词推断。

## 声明烹饪特点

```xml
<modExtensions>
  <li Class="RimDreamCuisine.CuisineEquipmentExtension">
    <cookwareKeys>
      <li>oven</li>
    </cookwareKeys>
    <features>
      <li>
        <key>MyMod_PreciseTemperature</key>
        <labelKey>MyMod_PreciseTemperature_Label</labelKey>
        <descriptionKey>MyMod_PreciseTemperature_Description</descriptionKey>
        <cookwareKey>oven</cookwareKey>
        <difficultyOffset>-1</difficultyOffset>
        <successChanceOffset>0.05</successChanceOffset>
        <failureFireChanceMultiplier>0.5</failureFireChanceMultiplier>
        <affinityBonus>2</affinityBonus>
        <priority>100</priority>
      </li>
    </features>
  </li>
</modExtensions>
```

字段说明：

| 字段 | 含义 |
|---|---|
| `key` | 特点的稳定标识。建议使用 `PackageId_FeatureName`。 |
| `labelKey` | 特点名称的 Keyed 本地化键。 |
| `descriptionKey` | 特点说明的 Keyed 本地化键。 |
| `label` | 无本地化时的直接名称；优先使用 `labelKey`。 |
| `description` | 无本地化时的直接说明；优先使用 `descriptionKey`。 |
| `cookwareKey` | 只在指定厨具能力下生效。留空表示对该设备声明的所有能力生效。 |
| `difficultyOffset` | 加到料理难度上的数值。负数更容易，正数更困难。 |
| `successChanceOffset` | 成功率的绝对加减值；`0.05` 表示增加 5 个百分点。 |
| `failureFireChanceMultiplier` | 失败起火概率倍率；`0.5` 表示减半，`0` 表示不会因该机制起火。多个特点相乘。 |
| `affinityBonus` | 生产调度的设备适配分；越高越优先把对应料理交给该设备。它不直接增加料理属性。 |
| `priority` | 特点在界面中的排序，数值越高越靠前。 |

至少需要填写 `key`、`label` 或 `labelKey` 之一，否则该特点会被忽略。多个适用特点的难度、成功率和适配分相加，起火倍率相乘。

建议把单个特点控制在以下范围，避免压过厨师、星级与食材：

- `difficultyOffset`：`-1.5` 到 `1.5`
- `successChanceOffset`：`-0.10` 到 `0.10`
- `failureFireChanceMultiplier`：`0.25` 到 `2`
- `affinityBonus`：`0` 到 `4`

便携厨具只作为缺少实体设备时的兜底，不承载实体设备特点，因此这些加成不会应用到便携厨具。

## 本地化

第三方模组在自己的语言包中提供普通 Keyed 文本：

```xml
<LanguageData>
  <MyMod_PreciseTemperature_Label>精准控温</MyMod_PreciseTemperature_Label>
  <MyMod_PreciseTemperature_Description>难度 -1，失败率降低，高星料理制作更稳定。</MyMod_PreciseTemperature_Description>
</LanguageData>
```

## 给已有建筑追加扩展

如果建筑由另一个模组定义，应使用补丁追加 `li`，不要覆盖整个 `modExtensions`：

```xml
<Patch>
  <Operation Class="PatchOperationAdd">
    <xpath>Defs/ThingDef[defName="MyMod_PrecisionOven"]/modExtensions</xpath>
    <value>
      <li Class="RimDreamCuisine.CuisineEquipmentExtension">
        <cookwareKeys><li>oven</li></cookwareKeys>
      </li>
    </value>
  </Operation>
</Patch>
```

如果目标没有 `<modExtensions>` 节点，需要先用一个条件补丁创建该节点，再追加扩展。可复制的完整条件补丁位于 `DeveloperAPI/Example/CuisineEquipmentExtension.xml`。

## 行为边界

- 料理研发入口会把声明了厨具能力的 `Building_WorkTable` 识别为料理设备。
- 实体设备需位于同一地图、可用且距离料理网络入口 20 格以内。
- 同类设备有多个时，玩家选择设备类型后默认使用最近的有效实体。
- 取消链接不会删除设备上的原有账单。
- 加工备菜只读取已链接设备原生拥有的加工配方，并把账单交给原设备执行。
- 不要为了兼容 Cuisine Story 把外部加工配方复制到料理工作台。
- 一个 `ThingDef` 只应放一个 `CuisineEquipmentExtension`，在其中列出全部能力和特点。

## 完整示例

参见 [`Example/CuisineEquipmentExtension.xml`](Example/CuisineEquipmentExtension.xml)。
