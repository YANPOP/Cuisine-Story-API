# 模组包级兼容 XML 接口

`CuisineCompatibilityDef` 用于声明一个外部模组提供哪类料理内容。Cuisine Story 内置兼容名单也使用此接口，不再写死在中央 C# 注册表中。

```xml
<Defs>
  <RimDreamCuisine.CuisineCompatibilityDef>
    <defName>MyMod_CuisineCompatibility</defName>
    <packageIds><li>Author.MyFoodMod</li></packageIds>
    <capabilities>
      <li>Ingredients</li>
      <li>Recipes</li>
      <li>Textures</li>
    </capabilities>
  </RimDreamCuisine.CuisineCompatibilityDef>
</Defs>
```

## 字段

| 字段 | 含义 |
|---|---|
| `packageIds` | 完整 PackageId 列表，不区分大小写。优先使用此项。 |
| `packageIdPrefixes` | 系列分包的稳定 PackageId 前缀。只应用于确实共享同一前缀和语义的模组系列。 |
| `capabilities` | 此模组交给通用兼容引擎处理的能力。 |

能力值包括 `Ingredients`、`Recipes`、`Textures`、`Race` 和 `Water`。相同 PackageId 的多条声明会合并能力，不会互相覆盖。XML 只声明兼容范围；不会改写外部工作台的 `recipes` 或 `RecipeDef.recipeUsers`。

精确到单个内容时继续使用：

- `CuisineIngredientExtension`：食材角色、分量、分组、形态与八维。
- `CuisineRecipeCompatibilityExtension`：配方角色、厨具、批量家族与接管权限。
- `CuisineEquipmentExtension`：设备厨具能力和烹饪特点。

只有需要任务、账单、食用效果、种族动态 Def 或外部框架调用的行为才应编写 C# 适配器。完整示例见 `DeveloperAPI/Example/CuisinePackageCompatibility.xml`。
