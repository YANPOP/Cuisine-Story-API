# Cuisine Story Developer API 2.2

For XML-only cooking-equipment integration, read [`COOKWARE_XML_en.md`](COOKWARE_XML_en.md). Recipe roles, cookware, batch families, and takeover boundaries are documented in [`RECIPE_XML_en.md`](RECIPE_XML_en.md). Neither interface requires a C# adapter.

Registration calls may run before the Cuisine Story core service is initialized; the API queues and replays them when the service becomes available. Naming and texture providers are keyed by `ownerId + provider.Id`, so one mod may register multiple providers. Treat exposed `ThingDef` references as read-only.

Restaurant and production integrations can use `GetProductionYield` for the actual yield of a serving size and batch mode, and `IsCuisineWorkTable` to identify Cuisine Story worktables without referencing internal bill or building classes.

Version 2.0 adds contract-aware availability, meal-instance snapshots, restaurant order markers, and a stable menu UI bridge. Restaurant integrations now need only `CuisineStory.API.dll` and should not reference the core assembly.
Version 2.5 adds `GetQualityTraits(dishId)`, returning the manually selected dimension-mutation mask for a five-star, five-layer dish. `CuisineStoryApi.QualityTraitRarity` identifies the rarity bit for restaurant premium-acceptance pricing.

Version 2.1 adds `CuisineDishSnapshot.AttachedMealEnabled` and `SetAttachedMealEnabled`. The selected side and its enabled state are independent, so temporarily disabling it does not discard the player's choice.

Version 2.2 adds the optional `ICuisineFacilityAffinityService`. Production schedulers can rank worktables against a dish's cookware and cooking method, allowing grilled dishes to prefer grills, baked dishes to prefer ovens, and workload balancing to remain the fallback.

`CuisineDimension` and `CuisineDishSnapshot.GetDimension` provide stable eight-dimension access. Race, faction, and culture mods can implement `ICuisineConsumerPreferenceProvider` to adjust desired dimensions, weights, semantic food preferences, price sensitivity, and spending power. Providers run only when a diner profile is built and should not start recurring scans or mutate Pawn/Def data.

`CuisineStory.API.dll` is the stable contract assembly for Cuisine Story. Third-party mods should reference it instead of accessing `CuisineProgress`, `CuisineDishRecord`, `Bill_Cuisine`, dynamic `RecipeDef` instances, or RecipeKey generation.

## Referencing the API

```xml
<Reference Include="CuisineStory.API">
  <HintPath>path\to\Cuisine Story\Assemblies\CuisineStory.API.dll</HintPath>
  <Private>false</Private>
</Reference>
```

Hard dependencies should declare `rimdream.rimcuisine`. Optional integrations should place API-dependent code in a separate compatibility assembly loaded through `LoadFolders.xml` with `IfModActive="rimdream.rimcuisine"`.

## Compatibility contract

- Read the version through `CuisineStoryApi.ApiVersion`.
- Query optional features with `CuisineStoryApi.HasCapability(...)`.
- Dish and ingredient snapshots are immutable views. Do not retain object references.
- Persist `DishId`; RecipeKey is provided only for legacy and current-session matching.
- Register providers with a stable, unique owner ID, preferably the mod package ID.
- Re-registering the same provider type under the same owner ID replaces the old registration.
- The API exposes no per-tick callback.
- Provider exceptions are isolated and each repeated failure is logged only once.

## Features

- Read-only dish and ingredient snapshots.
- Dish recognition, production validation, ingredient requirements, value calculation, and safe bill creation.
- Cached ingredient semantics and per-serving profile providers.
- Consumption effects, external need satisfaction, and dietary rules.
- Contract-driven bilingual naming rules.
- Strictly tagged texture providers.
- Produced, failed, consumed, unlocked, upgraded, customized, and menu-change events.

## Contract-aware availability

Use `GetProductionAvailability(dishId, map, servingSize, batches)` for stock checks. It aggregates locked slots and same-grade/same-group substitution pools, and performs exact allocation when pools overlap. Use `CanMakeOneBatch` for sold-out state and `CanMakeRequestedBatches` for target stock. Do not infer availability from the representative defs in `CuisineDishSnapshot.Ingredients`.

## Facility affinity

```csharp
float affinity = CuisineStoryApi.FacilityAffinityService?
    .GetFacilityAffinity(table, dish.CookwareKey, dish.CookingMethod) ?? 0f;
```

Higher scores indicate a better specialization match; `0` means no special preference. The service reads cached facility semantics and does not mutate the worktable or its bills. Callers should resolve equal scores using their own continuity and workload rules.

## Meal instances and menu integration

- `TryGetMealInstance` returns the stable IDs, serving size/count, and restaurant order ID.
- `SetRestaurantOrderId` updates the order marker without casting to the core meal class.
- `IsCuisineRecipe` identifies core dynamic recipes.
- `OpenMenuManagement` opens the core menu window without referencing its type.
- `ICuisineRestaurantMenuProvider` accepts `dishId`-based menu additions and supplies the optional restaurant side panel.

Naming providers must produce natural localized dish names. English names should follow ordinary culinary phrasing rather than translating Chinese name components word by word.

Texture providers should prepare their candidate tables at startup. Do not scan folders during selection. Every supplied tag must match the dish context before a candidate can enter the weighted pool.

See `DeveloperAPI/Example` for a minimal integration. Repast House is the first production reference implementation.

`CuisineRestaurantApi` and `CuisineRestaurantMenuApi` remain available as legacy compatibility facades. New integrations should use `CuisineStory.API.dll`.
