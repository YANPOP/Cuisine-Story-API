# Package-level compatibility XML

`CuisineCompatibilityDef` declares which kinds of culinary content an external package provides. Cuisine Story's built-in package registry uses the same XML contract instead of a compiled C# package list.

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

`packageIds` contains exact, case-insensitive package IDs. `packageIdPrefixes` is available for a genuine module family with a stable shared prefix. Multiple declarations for the same package are merged.

Supported capabilities are `Ingredients`, `Recipes`, `Textures`, `Race`, and `Water`. These opt a package into Cuisine Story's generic engines; they do not rewrite external worktable recipe lists or `RecipeDef.recipeUsers`.

Use `CuisineIngredientExtension`, `CuisineRecipeCompatibilityExtension`, and `CuisineEquipmentExtension` for exact Def declarations. Keep C# adapters only for jobs, bills, ingestion effects, dynamically generated race Defs, or external framework calls. See `DeveloperAPI/Example/CuisinePackageCompatibility.xml` for a complete example.
