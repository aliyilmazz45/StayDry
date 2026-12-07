using System;
using System.Linq;
using StayDry.Shop;
using StayDry.Splash;

namespace StayDry.Run
{
    /// <summary>S22 pure formatting rules for personal best, cosmetic target progress and real hit cause. Never fabricates near-misses.</summary>
    public static class ReturnLoopSummary
    {
        public static string FormatDistanceRecord(double runDistance, double bestDistance, bool isNewRecord)
        {
            double dist = Math.Max(0, runDistance);
            double best = Math.Max(dist, Math.Max(0, bestDistance));
            if (isNewRecord && dist >= 1.0)
                return $"En uzak: {dist:0} m  ·  YENİ REKOR!";
            if (best - dist >= 1.0)
                return $"En uzak: {dist:0} m  ·  Rekor: {best:0} m ({best - dist:0} m kaldı)";
            return $"En uzak: {dist:0} m  ·  Rekor: {best:0} m";
        }

        public static string FormatCosmeticGoal(long totalGold, string[] unlockedAppearances)
        {
            ShopProduct nextLocked = null;
            var products = ShopCatalog.Products;
            for (int i = 0; i < products.Count; i++)
            {
                var p = products[i];
                if (p.Type != ShopProductType.Appearance) continue;
                bool owned = unlockedAppearances != null && unlockedAppearances.Contains(p.AppearanceId);
                if (!owned) { nextLocked = p; break; }
            }
            if (nextLocked == null) return "Tüm şemsiye görünümleri açık";
            long missing = nextLocked.Price - Math.Max(0, totalGold);
            if (missing <= 0) return $"Hedef hazır: {nextLocked.Title} mağazada alınabilir!";
            return $"Hedef ({nextLocked.Title}): {missing} altın kaldı";
        }

        public static string FormatHitCause(VehicleKind kind, int sourceSide)
        {
            string side = sourceSide < 0 ? "Sol" : sourceSide > 0 ? "Sağ" : "İki taraf";
            string vehicle = kind == VehicleKind.Motorcycle ? "motor" : kind == VehicleKind.Car ? "otomobil" : "minibüs";
            return $"{side} {vehicle} dalgası";
        }
    }
}
