# Cuisine Story 开发者 API 2.3

烹饪设备只需要 XML 声明时，请阅读 [`COOKWARE_XML_zh.md`](COOKWARE_XML_zh.md)。配方角色、厨具、批量家族与接管边界请阅读 [`RECIPE_XML_zh.md`](RECIPE_XML_zh.md)。这两套接口均不需要 C# 适配器。

注册调用可以早于 Cuisine Story 核心初始化，API 会暂存并在服务就绪后回放。命名规则和贴图提供器按 `ownerId + provider.Id` 区分，因此同一模组可以注册多个规则。运行时请把暴露的 `ThingDef` 视为只读对象。

餐厅或生产扩展可以使用 `GetProductionYield` 查询规格与批量模式对应的实际产物数，并使用 `IsCuisineWorkTable` 判断料理工作台，不需要引用内部 `Bill_Cuisine` 或建筑分类器。

2.0 增加契约感知的供应摘要、料理实例快照、餐厅订单标记和菜单 UI 桥。餐厅类模组现在只需引用 `CuisineStory.API.dll`，不应再引用料理核心程序集。
2.5 增加 `GetQualityTraits(dishId)`，以位掩码返回玩家为五星五镀层菜品手动选定的维度质变。稀有质变位为 `CuisineStoryApi.QualityTraitRarity`，餐厅模块可据此调整顾客的溢价接受率。

2.1 增加 `CuisineDishSnapshot.AttachedMealEnabled` 与 `SetAttachedMealEnabled`。搭配定义与启用状态彼此独立，因此临时禁用不会丢失玩家选择。

2.2 增加可选的 `ICuisineFacilityAffinityService`。生产调度模组可按菜品厨具与烹饪方式查询工作台适配分数，让烧烤优先进入烤架、烘烤优先进入烤炉，并继续以负载均衡作为兜底。

2.3 增加 `CuisineVanillaMealBridge`。自由选材的“任意”食材契约可以通过
`CreateAnyTierRecipes` 一次生成简单、精致、奢侈三档料理系统配方；可选的
`CuisineVanillaMealDiet.Vegetarian` / `Carnivore` 用于对应原版素食与肉食分支。
桥接生成的仍是料理系统食物，不会把原版 `MealSimple`、`MealFine` 或
`MealLavish` 直接替换到第三方工作台，因此保留八维、料理记录、餐厅和订单链路。

`CuisineDimension` 和 `CuisineDishSnapshot.GetDimension` 提供稳定的八维访问。种族、派系和文化模组可通过 `ICuisineConsumerPreferenceProvider` 修改食客八维期望、权重、食材标签倾向、价格敏感度和消费能力；提供器只在食客画像建立时调用，不应启动持续扫描或修改 Pawn/Def。

`CuisineStory.API.dll` 是 Cuisine Story 的稳定契约程序集。第三方模组应引用该 DLL，而不是直接访问 `CuisineProgress`、`CuisineDishRecord`、`Bill_Cuisine`、动态 `RecipeDef` 或 RecipeKey 生成逻辑。

## 引用

```xml
<Reference Include="CuisineStory.API">
  <HintPath>路径\Cuisine Story\Assemblies\CuisineStory.API.dll</HintPath>
  <Private>false</Private>
</Reference>
```

硬依赖模组在 `About.xml` 声明 `rimdream.rimcuisine`。可选兼容应把引用 API 的代码放入独立兼容 DLL，并通过 `LoadFolders.xml` 的 `IfModActive="rimdream.rimcuisine"` 条件加载。

## 稳定性约定

- API 版本：`CuisineStoryApi.ApiVersion`。
- 功能查询：`CuisineStoryApi.HasCapability(...)`。
- `CuisineDishSnapshot` 与食材快照只读；不要保存对象引用。
- 跨存档数据保存 `DishId`。`RecipeKey` 仅用于兼容旧系统和当前运行期匹配。
- 注册时必须使用稳定、唯一的 `ownerId`，推荐使用模组 packageId。
- 同一个 ownerId 对同类提供器再次注册会替换旧注册。
- API 不提供逐 tick 回调。食用、制作、解锁等事件均为离散触发。
- 提供器异常会被核心隔离，同一错误只记录一次，避免刷日志。

## 料理查询

```csharp
if (CuisineStoryApi.TryGetDish(food, out CuisineDishSnapshot dish))
{
    Log.Message($"{dish.Label}: {dish.Stars} stars, nutrition {dish.Nutrition}");
}
```

快照包含稳定 ID、RecipeKey、名称、描述、贴图、厨具、烹饪方式、星级、八维、营养、分量、价格、保质期、主辅料、经典料理标记、婴儿可食以及奖励/惩罚。

## 食材注册

简单食材优先使用 `CuisineIngredientExtension` XML。整类食材、动态种族肉或按属性生成的食材使用：

- `ICuisineIngredientClassifier`
- `ICuisineIngredientProfileProvider`

注册只应在 Def 加载完成后进行。注册会清理对应分类或八维缓存；正常游戏过程中查询直接读取缓存。

严格分类优先级为：代码 API 注册、XML 扩展、原版分类、专属兼容、结构推断、关键词兜底。

## 制作接口

```csharp
var request = new CuisineProductionRequest
{
    DishId = dish.DishId,
    ServingSize = CuisineServingSize.Medium,
    BatchCount = 1,
    OrderId = "your-mod:order-42"
};
CuisineStoryApi.Service.TryAddBill(table, request, out Bill bill, out string reason);
```

核心负责动态 RecipeDef、通用星级产物、规格、分餐、x1/x4 与订单标记。第三方不要自行构造 `Bill_Cuisine`。

### 设施适配评分

```csharp
float affinity = CuisineStoryApi.FacilityAffinityService?
    .GetFacilityAffinity(table, dish.CookwareKey, dish.CookingMethod) ?? 0f;
```

分数越高表示设备越适合该烹饪方式，`0` 表示没有特殊偏好。该接口只返回缓存后的设施语义，不修改工作台或账单；调用方应在同分时自行处理原工作台延续与负载均衡。

### 契约库存判断

```csharp
CuisineProductionAvailability availability = CuisineStoryApi.Service
    .GetProductionAvailability(dish.DishId, map, CuisineServingSize.Medium, requestedBatches: 4);
```

该接口按锁定槽或“同级同组”弹性候选池统计库存，并在候选池交叉时执行精确分配。`CanMakeOneBatch` 用于售罄判断，`CanMakeRequestedBatches` 用于备料阈值；`Ingredients` 返回材料组名称、候选、现有数量和需求数量。不要再按 `CuisineDishSnapshot.Ingredients` 中的代表 Def 自行判断库存。

### 料理实例与菜单

- `TryGetMealInstance`：读取实例的 `DishId`、`RecipeKey`、份量规格、分餐数和餐厅订单 ID。
- `SetRestaurantOrderId`：设置或清除订单标记，不需要强转 `Thing_CuisineMeal`。
- `IsCuisineRecipe`：排除料理核心动态配方。
- `OpenMenuManagement`：打开料理菜单管理，不需要引用核心窗口类型。
- `ICuisineRestaurantMenuProvider`：通过 `dishId` 接收加入菜单请求并绘制可选餐厅侧栏。

## 食用与需求

- `ICuisineConsumptionEffectProvider`：食用后施加效果。
- `ICuisineNeedSatisfactionProvider`：满足外部需求。
- `ICuisineDietaryRule`：在原版 `WillEat` 判定后拒绝不适合的料理。

这些提供器只在实际进食或选食时调用，不产生地图周期扫描。

## 命名规则

实现 `ICuisineDishNamingRule`，声明稳定 ID 和优先级。规则接收严格分类后的原料快照、厨具、烹饪方式和当前语言。

命名规则应同时处理中文与英文；英文菜名应使用自然的菜品结构，避免逐词直译。不要直接替换核心命名器或修改 RecipeKey。

## 贴图提供器

`ICuisineTextureProvider` 返回贴图路径、严格标签、优先级与权重。候选贴图的所有标签必须与料理的厨具、烹饪方式、菜品形式或材料语义匹配，才会进入抽取池。

贴图提供器不应在调用时扫描文件夹；请在模组初始化时准备候选表。

## 事件

- `DishProduced`
- `DishFailed`
- `DishConsumed`
- `DishUnlocked`
- `DishUpgraded`
- `DishCustomized`
- `MenuChanged`

事件参数为只读快照。不要在事件中执行地图全量扫描。

完整示例见 `DeveloperAPI/Example`。Repast House 是 API 的首个实际参考使用者。

## 旧接口

`CuisineRestaurantApi` 与 `CuisineRestaurantMenuApi` 暂时保留为兼容层。新模组不应继续依赖它们；后续内部架构调整只承诺维持 `CuisineStory.API.dll` 的兼容性。
