# 兼容层规则与优先级

## 分层优先级（从高到低）

1. **配方 XML 声明** `RimDreamCuisine.CuisineRecipeCompatibilityExtension`
   `role`、`cookwareKey`、`canonicalRecipeDefName`、`batchFamily`、`batchMultiplier`、
   `allowTakeover`、`allowProcessingLink`，以及 `ingredientRoles`（按 `defName` 或物品类别
   声明该配料在本配方里是主料还是辅料，类别会向上匹配父类）。
2. **设备 XML 声明** `RimDreamCuisine.CuisineEquipmentExtension`
   `cookwareKeys` 与 `features`。
3. **内置逐模组适配器**（VCE、中世纪、VGP、Vivi、MMTM、Alpha Bees 等）。
4. **语义索引**：按配方名与产品名打分，得到 Low / Medium / High 置信度，并推断厨具。
5. **通用词表** `CuisineSemanticLexicon`：厨具关键词。
6. 默认值（`pan`）。

只要上层给出结论，下层不再参与。**声明永远高于推断**：写了 `cookwareKey` 就不会被
名称里出现的某个关键词覆盖；这一条由 `CuisineRecipeStationPolicy` 与语义索引共同保证，
校验脚本会检查声明优先的判断没有被改动。

## 置信度策略

- **High / Medium**：允许转化、允许使用来源菜名、允许接管（隐藏）原配方。
- **Low**：仍然允许转化，但**不借用来源菜名、不隐藏原配方**——拿不准就不动别人的东西。
- 带 XML 声明的配方跳过置信度门槛。

想吃掉一个没被识别好的模组，优先给它写声明，而不是把词表放宽到可能误伤其他模组。

## 配方读取规则

本模组用「虚拟返回配方」把被接管的配方还原到原工作台上，实现方式是补丁覆盖
`ThingDef.AllRecipes`。因此：

- 读取配方请走 `thing.def.AllRecipes` 或 `CuisineReturnedRecipeRegistry`；
- **不要直接读** `ThingDef.recipes` 或 `RecipeDef.recipeUsers`——这两个字段保持原样，
  直接读会看不到返回的配方，还会让工作分配与界面不一致（历史上「能加账单但小人不能做」
  就来自这种不一致）。

## 诊断入口（开发者菜单 `Cuisine Story`）

- `Export compatibility report`：按包统计配方数、置信度分布、可食用产品数、
  第三方成品料理数、已转化数。
- `Log external recipe semantic report`：列出中置信的加工候选。
- `Export current advanced recipes`：含 `SssCount`（八维中达到 SSS 的个数，即镀层数），
  用于衡量 8SSS 这个天花板。
- `Export ingredient quality report`：食材八维与等级。
