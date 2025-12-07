using System;
using System.Linq;
using System.Threading.Tasks;
using Core;
using UnityEngine;

namespace Shop
{
    public static class BundlePurchaseHandler
    {
        public static bool CanPurchase(Bundle bundle)
        {
            var playerData = PlayerData.Instance;
            var costsByResource = bundle.Costs
                .Where(c => c != null)
                .GroupBy(c => c.Name)
                .ToList();

            foreach (var group in costsByResource) {
                string resourceName = group.Key;
                int totalRequired = group.Sum(c => c.GetRequiredAmount());

                var resource = playerData.GetAllResources()
                    .FirstOrDefault(r => r.Name == resourceName);

                if (resource == null)
                    return false;

                if (resource is IResource<int> intResource) {
                    if (intResource.Value < totalRequired)
                        return false;
                }
                else {
                    return false;
                }
            }

            foreach (var reward in bundle.Rewards) {
                if (reward != null && !reward.CanApply(playerData)) {
                    return false;
                }
            }

            return true;
        }

        public static async Task PurchaseAsync(Bundle bundle)
        {
            await Task.Delay(TimeSpan.FromSeconds(3));

            foreach (var bundleCost in bundle.Costs) {
                bundleCost.Spend(PlayerData.Instance);
            }

            foreach (var reward in bundle.Rewards) {
                if (reward.CanApply(PlayerData.Instance)) {
                    reward.Apply(PlayerData.Instance);
                }
                else {
                    Debug.LogError($"Can't Apply reward {reward.Name}");
                }
            }
        }
    }
}