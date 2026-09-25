# Cookware and cooking-equipment XML contract

See [`PACKAGE_XML_en.md`](PACKAGE_XML_en.md) for package-level content discovery. This contract declares the cookware capabilities and features of a specific building.

Third-party mods can declare which Cuisine Story cookware roles a building can perform and which cooking features it provides. This contract requires no C# and no reference to `CuisineStory.API.dll`; add Cuisine Story as a hard dependency and attach the XML extension to the equipment `ThingDef`.

Cuisine Story reads these declarations to build equipment links. It does not copy, remove, or rewrite third-party `ThingDef.recipes`, `RecipeDef.recipeUsers`, or existing bills. Processing recipes remain owned by their source mod. After the physical device is linked, the preparation page reads its native recipes and submits new bills to that device itself.

## About.xml dependency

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

## Minimal declaration

Add the extension directly to the cooking device's `ThingDef.modExtensions`:

```xml
<modExtensions>
  <li Class="RimDreamCuisine.CuisineEquipmentExtension">
    <cookwareKeys>
      <li>oven</li>
    </cookwareKeys>
  </li>
</modExtensions>
```

A building may declare multiple capabilities:

```xml
<cookwareKeys>
  <li>pan</li>
  <li>grill</li>
</cookwareKeys>
```

Stable capability keys:

| Key | UI cookware | Typical use |
|---|---|---|
| `pan` | Frying pan | Frying, stir-frying, wok cooking |
| `pot` | Stockpot | Stewing, boiling, soups |
| `steamer` | Steamer | Steaming |
| `grill` | Grill | Barbecue and open-flame grilling |
| `oven` | Oven | Baking and roasting |
| `board` | Mixing bowl | Cold preparation, mixing, and cutting |

Keys are case-sensitive; use the lowercase forms above. Unknown keys are ignored. When an explicit declaration exists, it takes precedence over name-based building inference.

## Cooking features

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

Fields:

| Field | Meaning |
|---|---|
| `key` | Stable feature ID. Prefer `PackageId_FeatureName`. |
| `labelKey` | Keyed translation key for the feature name. |
| `descriptionKey` | Keyed translation key for its description. |
| `label` | Direct non-localized name; prefer `labelKey`. |
| `description` | Direct non-localized description; prefer `descriptionKey`. |
| `cookwareKey` | Limits the feature to one capability. Empty means every declared capability on this device. |
| `difficultyOffset` | Added to dish difficulty. Negative is easier; positive is harder. |
| `successChanceOffset` | Absolute success-chance adjustment; `0.05` means five percentage points. |
| `failureFireChanceMultiplier` | Failed-cooking fire chance multiplier. `0.5` halves it and `0` disables fires from this mechanism. Multiple features multiply. |
| `affinityBonus` | Production-scheduler affinity. Higher values make matching dishes prefer this device; this does not directly increase dish stats. |
| `priority` | UI order; higher values appear first. |

At least one of `key`, `label`, or `labelKey` is required. Difficulty, success chance, and affinity are additive across applicable features; fire multipliers are multiplicative.

Recommended range per feature:

- `difficultyOffset`: `-1.5` to `1.5`
- `successChanceOffset`: `-0.10` to `0.10`
- `failureFireChanceMultiplier`: `0.25` to `2`
- `affinityBonus`: `0` to `4`

Portable cookware is only a fallback when no physical appliance is available. It does not inherit physical-device features, so these modifiers never apply to portable cookware.

## Localization

Provide normal Keyed entries in the third-party mod's language folders:

```xml
<LanguageData>
  <MyMod_PreciseTemperature_Label>Precise temperature</MyMod_PreciseTemperature_Label>
  <MyMod_PreciseTemperature_Description>Difficulty -1, fewer failures, and more stable high-star cooking.</MyMod_PreciseTemperature_Description>
</LanguageData>
```

## Patching an existing building

When another mod owns the building, append an extension `li`; do not replace the complete `modExtensions` list:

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

If the target has no `<modExtensions>` node, create it through a conditional patch before appending the extension. A complete conditional example is available at `DeveloperAPI/Example/CuisineEquipmentExtension.xml`.

## Behavioral boundaries

- A `Building_WorkTable` declaring a cookware capability is recognized as Cuisine equipment.
- Physical equipment must be usable, on the same map, and within 20 cells of the Cuisine network entry.
- When several devices of the same type exist, selecting that type defaults to the nearest valid physical device.
- Unlinking does not remove existing bills from the appliance.
- The preparation page reads only native processing recipes on linked equipment and submits the bill to the original appliance.
- Do not copy external processing recipes onto a Cuisine worktable for compatibility.
- Put only one `CuisineEquipmentExtension` on a `ThingDef`; list every capability and feature inside it.

## Complete example

See [`Example/CuisineEquipmentExtension.xml`](Example/CuisineEquipmentExtension.xml).
