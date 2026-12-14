using AciesExamProject.Models;

namespace AciesExamProject.Services;

// Palleoptimeringsalgoritme, som fordeler elementer på paller ud fra indstillingerne i Settings.
public class OptimizationAlgorithmService : IOptimizationAlgorithmService {

    public PackagePlan CalculatePackagePlan(List<Order> orders, List<Pallet> pallets, Settings settings) {
        if (settings == null) throw new ArgumentNullException(nameof(settings));
        if (orders == null || orders.Count == 0) throw new ArgumentException("Der skal vælges mindst én ordre.");
        if (pallets == null || pallets.Count == 0) throw new ArgumentException("Der skal være mindst én palle.");

        // 1. Find aktive paller og sortér mindste palles areal (længde * bredde) først
        List<Pallet> activePallets = new List<Pallet>();
        foreach (Pallet p in pallets) {
            if (p.Active)
                activePallets.Add(p);
        }

        if (activePallets.Count == 0)
            throw new InvalidOperationException("Ingen aktive paller fundet.");

        activePallets.Sort((a, b) => (a.Length * a.Width).CompareTo(b.Length * b.Width));

        // 2. Saml alle elementer fra ordrerne og sortér længste først
        List<Element> allElements = new List<Element>();
        foreach (Order order in orders) {
            foreach (Element element in order.Elements) {
                allElements.Add(element);
            }
        }

        if (allElements.Count == 0)
            throw new ArgumentException("Ordrerne indeholder ingen elementer.");

        allElements.Sort((a, b) => b.Length.CompareTo(a.Length));

        // 3. Opret selve pakkeplanen
        // Settings klones til en ny instans, da EF Core ikke tillader 1:1-relationer med samme entitet (PackagePlan -> Settings)
        PackagePlan plan = new PackagePlan {
            CreatedDate = DateTime.UtcNow,
            Completed = false,
            Orders = orders,
            Settings = CloneSettings(settings)
        };

        // Holder styr på hvilke paller, der er åbne (har elementer på sig), så vi kan forsøge at lægge nye elementer på dem
        List<Pallet> openPallets = new List<Pallet>();

        // 4. Fordel hvert element på en palle
        foreach (Element element in allElements) {
            // Særregel: SpecialElement må ikke dele palle med andre elementer
            if (element.SpecialElement) {
                Pallet template = FindSmallestValidPallet(element, activePallets, settings);
                Pallet specialPallet = ClonePallet(template);
                element.SlotNumber = 1;
                specialPallet.Elements.Add(element);
                plan.Pallets.Add(specialPallet);
                continue;
            }

            // Forsøg at lægge elementet på en allerede åben palle
            bool placed = false;
            foreach (Pallet openPallet in openPallets) {
                if (TryPlaceOnPallet(openPallet, element, settings)) {
                    placed = true;
                    break;
                }
            }

            // Hvis der ikke var plads, åbnes en ny palle
            if (!placed) {
                Pallet template = FindSmallestValidPallet(element, activePallets, settings);
                Pallet newPallet = ClonePallet(template);
                element.SlotNumber = 1;
                newPallet.Elements.Add(element);

                openPallets.Add(newPallet);
                plan.Pallets.Add(newPallet);
            }
        }

        return plan;
    }

    // Finder den mindste aktive palle, som elementet fysisk kan være på
    private static Pallet FindSmallestValidPallet(Element element, List<Pallet> activePallets, Settings settings) {
        foreach (Pallet p in activePallets) {
            if (FitsDimensions(element, p, settings))
                return p;
        }

        throw new InvalidOperationException($"Element {element.Id} passer ikke på nogen aktiv palle.");
    }

    // Tjekker om elementet kan ligge ved siden af de eksisterende elementer på pallen
    private static bool TryPlaceOnPallet(Pallet pallet, Element element, Settings settings) {
        if (pallet.Elements.Count >= settings.MaxSpaces)
            return false;

        if (!FitsDimensions(element, pallet, settings))
            return false;

        if (GetCurrentWeight(pallet) + element.Weight > pallet.MaxWeight)
            return false;

        double buffer = pallet.Elements.Count > 0 ? pallet.SpaceBuffer : 0;
        if (GetUsedWidth(pallet) + element.Width + buffer > pallet.Width)
            return false;

        element.SlotNumber = pallet.Elements.Count + 1;
        pallet.Elements.Add(element);
        return true;
    }

    // Tjekker mål, vægt og evt. rotation (bytter Height og Length)
    private static bool FitsDimensions(Element element, Pallet pallet, Settings settings) {
        if (!string.IsNullOrWhiteSpace(element.PalletType) &&
            !string.Equals(element.PalletType, pallet.Type, StringComparison.OrdinalIgnoreCase))
            return false;

        if (element.Weight > pallet.MaxWeight)
            return false;

        double maxLength = pallet.Length + settings.EndPlateAddition + pallet.ExcessLength;

        // Normal orientering
        if (element.Length <= maxLength && element.Height <= pallet.MaxHeight && element.Width <= pallet.Width)
            return true;

        // Roteret orientering
        bool canRotate = element.Rotatable && element.Weight <= settings.MaxRotatableWeight;
        if (canRotate && element.Height <= maxLength && element.Length <= pallet.MaxHeight && element.Width <= pallet.Width)
            return true;

        return false;
    }

    private static double GetCurrentWeight(Pallet pallet) {
        double weight = 0;
        foreach (Element e in pallet.Elements) {
            weight += e.Weight;
        }
        return weight;
    }

    private static double GetUsedWidth(Pallet pallet) {
        double width = 0;
        foreach (Element e in pallet.Elements) {
            width += e.Width;
        }
        if (pallet.Elements.Count > 1) {
            width += (pallet.Elements.Count - 1) * pallet.SpaceBuffer;
        }
        return width;
    }

    // Kloner palle-skabelon uden Id, så samme palle-type kan genbruges i planen
    private static Pallet ClonePallet(Pallet template) {
        return new Pallet {
            Height = template.Height,
            Length = template.Length,
            Width = template.Width,
            Weight = template.Weight,
            Type = template.Type,
            MaxHeight = template.MaxHeight,
            MaxWeight = template.MaxWeight,
            ExcessLength = template.ExcessLength,
            SpecialPallet = template.SpecialPallet,
            SpaceBuffer = template.SpaceBuffer,
            Active = template.Active
        };
    }

    // Kloner Settings uden Id pga. 1:1-relationen til PackagePlan i EF Core
    private static Settings CloneSettings(Settings source) {
        return new Settings {
            MaxLayers = source.MaxLayers,
            MaxSpaces = source.MaxSpaces,
            MaxRotatableWeight = source.MaxRotatableWeight,
            MaxStackingHeight = source.MaxStackingHeight,
            EndPlateAddition = source.EndPlateAddition,
            MaxElementStackingWeight = source.MaxElementStackingWeight
        };
    }
}