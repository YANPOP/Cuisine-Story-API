# Localized dish naming

Cuisine Story selects a dish concept once and renders it through keyed language
templates. A translation pack does not need a C# naming provider.

## Translating a naming rule

Translate the complete `CuisineStory_Name_*` value and keep its named tokens.
The full template controls local word order, punctuation and culinary wording.

```xml
<!-- English -->
<CuisineStory_Name_Braised>Braised {MAIN}</CuisineStory_Name_Braised>

<!-- A language may place the technique after the ingredient -->
<CuisineStory_Name_Braised>{MAIN} [localized braised form]</CuisineStory_Name_Braised>
```

Common tokens include `{MAIN}`, `{SECOND}`, `{FILLING}`, `{FLAVOR}`, `{DISH}`,
`{PREFIX}`, `{FIRST}` and `{DRUG}`. Do not translate token names.

Concrete ingredient names come from the active language's `ThingDef` labels,
including labels supplied by external mods. Abstract culinary terms such as
"mixed meat", "wild game" and cooking techniques are keyed by Cuisine Story.

## Local naming variants

A language can provide up to eight alternatives for a template:

```xml
<CuisineStory_Name_Braised_Variant0>{MAIN} [local style A]</CuisineStory_Name_Braised_Variant0>
<CuisineStory_Name_Braised_Variant1>[local style B] {MAIN}</CuisineStory_Name_Braised_Variant1>
```

When variants exist in the active language, Cuisine Story selects one from the
dish content using a stable hash. The same dish does not change names between UI
frames or game sessions. Without variants, the base key is used. Missing keys
fall back to English. Traditional Chinese falls back to Simplified Chinese
templates while remaining free to override their wording and variants.

Advanced/classic naming and common naming share the same semantic analysis.
Language templates only change presentation and cannot change recipe identity,
ingredient contracts, cooking method or classic-template eligibility.
