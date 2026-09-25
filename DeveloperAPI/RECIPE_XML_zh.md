# 配方兼容 XML 接口

模组整体可先通过 [`PACKAGE_XML_zh.md`](PACKAGE_XML_zh.md) 声明包级能力；本文件的扩展用于覆盖到具体配方。

第三方模组可以在 `RecipeDef.modExtensions` 中明确告诉 Cuisine Story 配方的角色。显式声明优先于包名、名称关键词和自动推断，不需要编写 C# 适配器。

```xml
<modExtensions>
  <li Class="RimDreamCuisine.CuisineRecipeCompatibilityExtension">
    <role>FinishedDish</role>
    <cookwareKey>oven</cookwareKey>
    <allowTakeover>true</allowTakeover>
  </li>
</modExtensions>
```

## 角色

| role | 含义 |
|---|---|
| `Auto` | 使用通用结构推断 |
| `FinishedDish` | 可导入料理系统的成品菜 |
| `Processing` | 加工品配方；保留原生设备归属，链接设备后显示 |
| `Beverage` | 饮品或酒类；不作为料理或加工配方接管 |
| `Excluded` | 完全排除 |

## 可选字段

| 字段 | 含义 |
|---|---|
| `cookwareKey` | `pan`、`pot`、`steamer`、`grill`、`oven` 或 `board` |
| `canonicalRecipeDefName` | 当前配方对应的单份/规范配方 DefName |
| `batchFamily` | 同一批量家族的稳定名称 |
| `batchMultiplier` | 产量倍率，单份为 `1`，四份为 `4` |
| `allowTakeover` | 是否允许隐藏原配方并返回料理版本；默认 `true` |
| `allowProcessingLink` | 加工配方是否允许进入设备链接系统；默认 `true` |

Cuisine Story 不会修改声明配方的 `recipeUsers`，也不会修改外部工作台的 `recipes`。原始设备归属始终是权威来源。

批量配方示例：

```xml
<li Class="RimDreamCuisine.CuisineRecipeCompatibilityExtension">
  <role>FinishedDish</role>
  <cookwareKey>grill</cookwareKey>
  <canonicalRecipeDefName>MyMod_GrilledFish</canonicalRecipeDefName>
  <batchFamily>MyMod_GrilledFish</batchFamily>
  <batchMultiplier>4</batchMultiplier>
</li>
```
