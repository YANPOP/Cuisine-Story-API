# Cuisine Story Developer API 1.1

Registration calls may run before the Cuisine Story core service is initialized; the API queues and replays them when the service becomes available. Naming and texture providers are keyed by `ownerId + provider.Id`, so one mod may register multiple providers. Treat exposed `ThingDef` references as read-only.

Restaurant and production integrations can use `GetProductionYield` for the actual yield of a serving size and batch mode, and `IsCuisineWorkTable` to identify Cuisine Story worktables without referencing internal bill or building classes.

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

Naming providers must produce natural localized dish names. English names should follow ordinary culinary phrasing rather than translating Chinese name components word by word.

Texture providers should prepare their candidate tables at startup. Do not scan folders during selection. Every supplied tag must match the dish context before a candidate can enter the weighted pool.

See `DeveloperAPI/Example` for a minimal integration. Repast House is the first production reference implementation.

`CuisineRestaurantApi` and `CuisineRestaurantMenuApi` remain available as legacy compatibility facades. New integrations should use `CuisineStory.API.dll`.
