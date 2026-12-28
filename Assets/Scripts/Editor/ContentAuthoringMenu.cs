#if UNITY_EDITOR
using System.IO;
using GameCore.Content;
using GameCore.PlayerData;
using UnityEditor;
using UnityEngine;

namespace GameCore.Editor
{
    /// <summary>Small bootstrap importer; it creates editable assets without changing source JSON files.</summary>
    public static class ContentAuthoringMenu
    {
        [MenuItem("VTT/Content/Create Catalog And Character Assets From Streaming Characters")]
        public static void ImportStreamingCharacters()
        {
            const string root = "Assets/Content/Authoring";
            const string catalogPath = root + "/ContentCatalog.asset";
            EnsureFolder(root);
            var catalog = AssetDatabase.LoadAssetAtPath<ContentCatalogAsset>(catalogPath);
            if (!catalog)
            {
                catalog = ScriptableObject.CreateInstance<ContentCatalogAsset>();
                AssetDatabase.CreateAsset(catalog, catalogPath);
            }

            string source = Path.Combine(Application.dataPath, "StreamingAssets/Characters");
            foreach (string file in Directory.GetFiles(source, "*.json"))
            {
                var data = PlayerDataJsonLoader.LoadFromFile(file);
                if (data == null || string.IsNullOrWhiteSpace(data.characterName)) continue;
                string safe = Sanitize(data.characterName);
                string path = root + "/" + safe + ".asset";
                var asset = AssetDatabase.LoadAssetAtPath<CharacterSheetAsset>(path);
                if (!asset) { asset = ScriptableObject.CreateInstance<CharacterSheetAsset>(); AssetDatabase.CreateAsset(asset, path); }
                asset.characterName = data.characterName; asset.characterClass = data.characterClass;
                asset.subclass = data.subclass; asset.level = data.level;
                asset.strength = data.strength; asset.dexterity = data.dexterity; asset.constitution = data.constitution;
                asset.intelligence = data.intelligence; asset.wisdom = data.wisdom; asset.charisma = data.charisma;
                asset.items.Clear(); asset.spells.Clear();
                foreach (var item in data.inventory ?? new System.Collections.Generic.List<SheetItem>())
                    if (item != null && !string.IsNullOrWhiteSpace(item.name))
                        asset.items.Add(new CharacterContentEntry { definitionId = "item." + Slug(item.name), quantity = item.quantity, equipped = item.equipped });
                foreach (var spell in data.spellbook ?? new System.Collections.Generic.List<SheetSpell>())
                    if (spell != null && !string.IsNullOrWhiteSpace(spell.name))
                        asset.spells.Add(new CharacterContentEntry { definitionId = "spell." + Slug(spell.name), prepared = spell.IsPrepared });
                EditorUtility.SetDirty(asset);
            }
            EditorUtility.SetDirty(catalog);
            AssetDatabase.SaveAssets(); AssetDatabase.Refresh();
            Debug.Log("Created editable character assets under Assets/Content/Authoring. Review IDs and add definitions to the catalog.");
        }

        private static void EnsureFolder(string path)
        {
            string[] parts = path.Split('/'); string current = parts[0];
            for (int i = 1; i < parts.Length; i++)
            {
                string next = current + "/" + parts[i];
                if (!AssetDatabase.IsValidFolder(next)) AssetDatabase.CreateFolder(current, parts[i]);
                current = next;
            }
        }
        private static string Sanitize(string value) => Slug(value).Replace("-", "_");
        private static string Slug(string value) => value.Trim().ToLowerInvariant().Replace(" ", "-").Replace("'", "");
    }
}
#endif
