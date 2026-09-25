# Compatibility Rules and Precedence

## Layer precedence (highest first)

1. **Recipe XML declaration** `RimDreamCuisine.CuisineRecipeCompatibilityExtension`
   `role`, `cookwareKey`, `canonicalRecipeDefName`, `batchFamily`, `batchMultiplier`,
   `allowTakeover`, `allowProcessingLink`, and `ingredientRoles` (declare whether an
   ingredient acts as a main or a supplement in that recipe, by `defName` or thing
   category; categories also match their parents).
2. **Equipment XML declaration** `RimDreamCuisine.CuisineEquipmentExtension`
   `cookwareKeys` and `features`.
3. **Built-in per-mod adapters** (VCE, Medieval Overhaul, VGP, Vivi, MMTM, Alpha Bees, ...).
4. **Semantic index**: scores recipe and product names into Low / Medium / High
   confidence and infers cookware.
5. **Shared vocabulary** `CuisineSemanticLexicon`: cookware keywords.
6. Default value (`pan`).

The first layer that produces an answer wins. **A declaration always outranks
inference**: a declared `cookwareKey` is never overridden by a keyword that happens to
appear in the name.

## Confidence policy

- **High / Medium**: may convert, may use the source dish name, may take over (hide)
  the source recipe.
- **Low**: may still convert, but **will not borrow the source name and will not hide
  the source recipe**.
- Declared recipes skip the confidence gate entirely.

When a mod is not recognised well, declare it in XML instead of widening the vocabulary
in ways that could misclassify other mods.

## Reading recipes

Returned recipes are virtual: the layer patches `ThingDef.AllRecipes` instead of
rewriting another mod's Defs. Therefore:

- read recipes through `thing.def.AllRecipes` or `CuisineReturnedRecipeRegistry`;
- do **not** read `ThingDef.recipes` or `RecipeDef.recipeUsers` directly — those stay
  untouched, so a direct read misses returned recipes and can desync the bill UI from
  work assignment.

## Diagnostics (developer menu `Cuisine Story`)

- `Export compatibility report`: per-package recipe counts, confidence distribution,
  edible products, third-party finished dishes and converted dishes.
- `Log external recipe semantic report`: medium-confidence processing candidates.
- `Export current advanced recipes`: includes `SssCount`, the number of dimensions at
  SSS (the plating count), which measures the 8-SSS ceiling.
- `Export ingredient quality report`: ingredient dimensions and grades.
