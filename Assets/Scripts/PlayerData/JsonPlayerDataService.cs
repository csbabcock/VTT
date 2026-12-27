using System;
using System.IO;
using UnityEngine;

namespace GameCore.PlayerData
{
    /// <summary>
    /// JSON-based implementation of <see cref="IPlayerDataService"/>.
    /// Player files take precedence over read-only templates with the same filename.
    /// </summary>
    public class JsonPlayerDataService : IPlayerDataService
    {
        private DnD5eCharacterData _dnD5eData;
        private readonly string _jsonFilePath;
        public string CharacterFileName => Path.GetFileName(_jsonFilePath);
        private string _loadedJson;
        private string _loadedPath;

        public event Action<ICharacterSheet> CharacterSheetChanged;

        /// <summary>
        /// Creates a new JsonPlayerDataService.
        /// </summary>
        /// <param name="jsonFilePath">Path to JSON file relative to StreamingAssets (e.g., "Characters/MyCharacter.json")</param>
        public JsonPlayerDataService(string jsonFilePath)
        {
            _jsonFilePath = jsonFilePath;
            LoadCharacterData();
        }

        /// <summary>
        /// Gets the D&D 5e character data (concrete ruleset model).
        /// </summary>
        public DnD5eCharacterData GetDnD5eCharacterData()
        {
            return _dnD5eData;
        }

        /// <inheritdoc />
        public ICharacterSheet GetCharacterSheet()
        {
            return _dnD5eData;
        }

        /// <summary>
        /// Loads character data from JSON file.
        /// </summary>
        private void LoadCharacterData()
        {
            _loadedJson = null;
            _loadedPath = null;
            if (string.IsNullOrEmpty(_jsonFilePath))
            {
                Debug.LogWarning("JsonPlayerDataService: No JSON file path provided. Using default character data.");
                _dnD5eData = new DnD5eCharacterData();
                return;
            }

            _dnD5eData = null;
            try
            {
                string path = Path.IsPathRooted(_jsonFilePath) ? _jsonFilePath :
                    PlayerDataFilePaths.FindCharacterFile(Path.GetFileName(_jsonFilePath));
                if (path != null)
                {
                    string json = File.ReadAllText(path);
                    _dnD5eData = PlayerDataJsonLoader.LoadFromJson(json);
                    if (_dnD5eData != null)
                    {
                        _loadedPath = Path.GetFullPath(path);
                        _loadedJson = json;
                    }
                }
            }
            catch (Exception ex) { Debug.LogError($"Cannot load character: {ex.Message}"); }

            if (_dnD5eData == null)
            {
                Debug.LogWarning($"JsonPlayerDataService: Failed to load character data from {_jsonFilePath}. Using default character data.");
                _dnD5eData = new DnD5eCharacterData();
            }
            else
            {
                Debug.Log($"JsonPlayerDataService: Successfully loaded character data for {_dnD5eData.characterName} from {_jsonFilePath}");
            }
        }

        /// <summary>
        /// Reloads character data from the JSON file.
        /// Useful if the file was edited externally.
        /// </summary>
        public void Reload()
        {
            LoadCharacterData();
            CharacterSheetChanged?.Invoke(_dnD5eData);
        }

        /// <summary>
        /// Saves the current character data back to the JSON file.
        /// </summary>
        public bool Save()
        {
            if (string.IsNullOrEmpty(_jsonFilePath) || _dnD5eData == null)
            {
                return false;
            }

            return TryWrite(_dnD5eData, out _);
        }

        public bool TrySaveEdit(string original, SheetEditData edit, out string error)
        {
            error = "The selected sheet changed. Reopen it before editing.";
            if (_loadedJson == null || SheetEditData.FromSheet(_dnD5eData).Serialize() != original)
                return false;
            var copy = PlayerDataJsonLoader.LoadFromJson(PlayerDataJsonLoader.ToJson(_dnD5eData, false));
            if (copy == null || !edit.TryApply(copy, out error) || !TryWrite(copy, out error)) return false;
            edit.TryApply(_dnD5eData, out _);
            NotifyChanged();
            return true;
        }

        private bool TryWrite(DnD5eCharacterData data, out string error)
        {
            error = "Reload the character before saving changes.";
            if (_loadedJson == null) return false;
            string temporary = null;
            try
            {
                string file = Path.GetFileName(_jsonFilePath);
                if (!string.Equals(Path.GetExtension(file), ".json", StringComparison.OrdinalIgnoreCase)) return false;
                string destination = PlayerDataFilePaths.GetPlayerCharacterPath(file);
                string source = PlayerDataFilePaths.FindCharacterFile(file);
                if (source == null || Path.GetFullPath(source) != _loadedPath || File.ReadAllText(source) != _loadedJson)
                {
                    error = "The character file changed on disk. Reload before editing.";
                    return false;
                }
                string json = PlayerDataJsonLoader.ToJson(data);
                temporary = destination + "." + Guid.NewGuid().ToString("N") + ".tmp";
                File.WriteAllText(temporary, json);
                if (source == destination) File.Replace(temporary, destination, null);
                else File.Move(temporary, destination);
                _loadedPath = Path.GetFullPath(destination);
                _loadedJson = json;
                error = null;
                return true;
            }
            catch (Exception ex)
            {
                Debug.LogWarning($"Character save failed: {ex.Message}");
                error = "Could not save the character. Check the player folder and try again.";
                return false;
            }
            finally
            {
                try { if (temporary != null && File.Exists(temporary)) File.Delete(temporary); }
                catch (Exception ex) { Debug.LogWarning(ex.Message); }
            }
        }

        /// <summary>Raises <see cref="CharacterSheetChanged"/> after the sheet has been mutated.</summary>
        public void NotifyChanged() => CharacterSheetChanged?.Invoke(_dnD5eData);
    }
}
