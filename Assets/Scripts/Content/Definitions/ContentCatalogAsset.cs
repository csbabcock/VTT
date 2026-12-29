using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace GameCore.Content
{
    /// <summary>Campaign content registry. Keep this asset small and publish a filtered copy per campaign.</summary>
    [CreateAssetMenu(fileName = "ContentCatalog", menuName = "VTT/Content/Content Catalog")]
    public sealed class ContentCatalogAsset : ScriptableObject
    {
        public static ContentCatalogAsset LoadParty() => Resources.Load<ContentCatalogAsset>("PartyContentCatalog");

        public List<SpellContentDefinition> spells = new();
        public List<WeaponContentDefinition> weapons = new();
        public List<ItemContentDefinition> items = new();
        public List<FeatureContentDefinition> features = new();
        public List<ContentPresentationProfile> presentations = new();

        public bool TryGetSpell(string id, out SpellContentDefinition value)
        {
            value = spells?.FirstOrDefault(x => x && x.id == id);
            return value;
        }

        public bool TryGetWeapon(string id, out WeaponContentDefinition value)
        {
            value = weapons?.FirstOrDefault(x => x && x.id == id);
            return value;
        }

        public bool TryGetItem(string id, out ItemContentDefinition value)
        {
            value = items?.FirstOrDefault(x => x && x.id == id);
            return value;
        }

        public bool TryGetFeature(string id, out FeatureContentDefinition value)
        {
            value = features?.FirstOrDefault(x => x && x.id == id);
            return value;
        }
    }
}
