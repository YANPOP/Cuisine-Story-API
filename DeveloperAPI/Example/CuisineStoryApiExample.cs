using CuisineStory.API;
using RimWorld;
using Verse;

namespace ExampleCuisineCompatibility
{
    [StaticConstructorOnStartup]
    public static class ExampleBootstrap
    {
        static ExampleBootstrap()
        {
            if (!CuisineStoryApi.IsAvailable) return;
            CuisineStoryApi.RegisterIngredientClassifier(
                "example.mod", new ExampleIngredientClassifier());
            CuisineStoryApi.RegisterConsumptionEffect(
                "example.mod", new ExampleConsumptionEffect());
            CuisineStoryApi.DishProduced += OnDishProduced;
        }

        private static void OnDishProduced(object sender, CuisineDishEventArgs args)
        {
            if (args?.Dish == null) return;
            Log.Message("[Example] Produced " + args.Dish.Label
                + ", stars=" + args.Dish.Stars);
        }
    }

    public sealed class ExampleIngredientClassifier : ICuisineIngredientClassifier
    {
        public bool TryClassify(ThingDef def, out CuisineIngredientRegistration registration)
        {
            registration = null;
            if (def?.defName != "Example_RareSpice") return false;
            registration = new CuisineIngredientRegistration
            {
                Role = CuisineIngredientRole.Supplement,
                AddTags = CuisineSemanticTag.Spice,
                PortionPerItem = .25f,
                EdibleRaw = true,
                BabyFoodAllowed = false,
                ParticipatesInNaming = true
            };
            return true;
        }
    }

    public sealed class ExampleConsumptionEffect : ICuisineConsumptionEffectProvider
    {
        public void Apply(CuisineConsumptionContext context)
        {
            if (context?.Ingester?.needs?.joy == null || context.Dish.Stars < 4) return;
            context.Ingester.needs.joy.CurLevel += .02f;
        }
    }
}
