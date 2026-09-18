# Recipe compatibility XML

Third-party mods can declare recipe semantics in `RecipeDef.modExtensions`. Explicit declarations take precedence over package lists, name tokens, and automatic inference, so no C# adapter is required.

```xml
<modExtensions>
  <li Class="RimDreamCuisine.CuisineRecipeCompatibilityExtension">
    <role>FinishedDish</role>
    <cookwareKey>oven</cookwareKey>
    <allowTakeover>true</allowTakeover>
  </li>
</modExtensions>
```

Supported roles are `Auto`, `FinishedDish`, `Processing`, `Beverage`, and `Excluded`.

Optional fields:

- `cookwareKey`: `pan`, `pot`, `steamer`, `grill`, `oven`, or `board`.
- `canonicalRecipeDefName`: canonical single-recipe identity.
- `batchFamily`: stable identity shared by proportional batch variants.
- `batchMultiplier`: `1` for the canonical recipe, `4` for a four-unit variant.
- `allowTakeover`: permits the Cuisine version to replace the visible native entry; defaults to `true`.
- `allowProcessingLink`: permits a processing recipe to appear after its native device is linked; defaults to `true`.

Cuisine Story never rewrites the declared recipe's `recipeUsers` or the external worktable's `recipes`. Native station ownership remains authoritative.
