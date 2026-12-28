using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using UnityEngine;

namespace GameCore.PlayerData
{
    /// <summary>
    /// Service for enumerating and managing character files.
    /// Provides methods to list available characters from both player and template directories.
    /// </summary>
    public static class CharacterFileService
    {
        /// <summary>
        /// Creates a new player file without replacing any existing character or template.
        /// The display name is never used as a path. A complete temporary file is published
        /// by a same-directory, non-overwriting rename only after its contents are flushed.
        /// </summary>
        public static bool TryCreatePlayerCharacter(DnD5eCharacterData data,
            out CharacterFileInfo fileInfo, out string error)
        {
            // Do not use GetPlayerCharactersDirectory here: directory creation must be
            // inside the failure boundary so an unwritable save location reaches the UI.
            return TryCreatePlayerCharacter(data,
                Path.Combine(Application.persistentDataPath, "Characters"), out fileInfo, out error);
        }

        /// <summary>
        /// Creates a character in an explicitly configured player store (also useful for
        /// isolated persistence tests). Bundled StreamingAssets are always read-only.
        /// </summary>
        public static bool TryCreatePlayerCharacter(DnD5eCharacterData data, string playerDirectory,
            out CharacterFileInfo fileInfo, out string error)
        {
            fileInfo = null;
            error = null;
            if (data == null || string.IsNullOrWhiteSpace(data.characterName) ||
                string.IsNullOrWhiteSpace(data.characterClass) || string.IsNullOrWhiteSpace(data.race) ||
                data.level < 1 || data.level > 20)
            {
                error = "Enter a character name and choose a valid race, class and level before saving.";
                return false;
            }

            string temporaryPath = null;
            bool ownsTemporaryFile = false;
            try
            {
                if (string.IsNullOrWhiteSpace(playerDirectory))
                    throw new ArgumentException("A player character directory is required.");

                string directory = Path.GetFullPath(playerDirectory);
                string bundledDirectory = Path.GetFullPath(Application.streamingAssetsPath)
                    .TrimEnd(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar);
                if (string.Equals(directory.TrimEnd(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar),
                        bundledDirectory, StringComparison.OrdinalIgnoreCase) ||
                    directory.StartsWith(bundledDirectory + Path.DirectorySeparatorChar, StringComparison.OrdinalIgnoreCase))
                    throw new ArgumentException("Bundled character templates are read-only.");

                string json = PlayerDataJsonLoader.ToJson(data);
                // Return the saved snapshot, not a mutable reference to the creation form.
                var savedData = JsonUtility.FromJson<DnD5eCharacterData>(json);
                string fileName = "Character-" + Guid.NewGuid().ToString("N") + ".json";
                string finalPath = Path.Combine(directory, fileName);
                Directory.CreateDirectory(directory);
                temporaryPath = Path.Combine(directory, "." + Guid.NewGuid().ToString("N") + ".tmp");
                byte[] bytes = new UTF8Encoding(false).GetBytes(json);
                using (var stream = new FileStream(temporaryPath, FileMode.CreateNew, FileAccess.Write, FileShare.None))
                {
                    ownsTemporaryFile = true;
                    stream.Write(bytes, 0, bytes.Length);
                    stream.Flush(true);
                }

                // File.Move's two-argument overload refuses to overwrite a destination.
                File.Move(temporaryPath, finalPath);
                temporaryPath = null;
                fileInfo = new CharacterFileInfo
                {
                    FileName = fileName,
                    FullPath = finalPath,
                    IsPlayerCreated = true,
                    CharacterData = savedData
                };
                return true;
            }
            catch (Exception ex)
            {
                error = "Could not save the character. Existing characters were not changed. " + ex.Message;
                return false;
            }
            finally
            {
                if (ownsTemporaryFile && temporaryPath != null)
                {
                    try { File.Delete(temporaryPath); }
                    catch (IOException) { /* An unpublished .tmp file is never enumerated as a character. */ }
                    catch (UnauthorizedAccessException) { }
                }
            }
        }

        /// <summary>
        /// Represents a character file with its metadata.
        /// </summary>
        public class CharacterFileInfo
        {
            public string FileName { get; set; }
            public string FullPath { get; set; }
            public bool IsPlayerCreated { get; set; }
            public DnD5eCharacterData CharacterData { get; set; }
        }

        /// <summary>
        /// Gets all available character files, combining player-created and template characters.
        /// Player-created characters take precedence if a file with the same name exists in both locations.
        /// </summary>
        /// <returns>List of character file information</returns>
        public static List<CharacterFileInfo> GetAllCharacterFiles()
        {
            var characterFiles = new Dictionary<string, CharacterFileInfo>();

            // First, load template characters (read-only, bundled with game)
            string templateDir = PlayerDataFilePaths.GetTemplateCharactersDirectory();
            if (Directory.Exists(templateDir))
            {
                LoadCharactersFromDirectory(templateDir, characterFiles, isPlayerCreated: false);
            }

            // Then, load player-created characters (writable, takes precedence)
            string playerDir = PlayerDataFilePaths.GetPlayerCharactersDirectory();
            if (Directory.Exists(playerDir))
            {
                LoadCharactersFromDirectory(playerDir, characterFiles, isPlayerCreated: true);
            }

            return characterFiles.Values.OrderBy(c => c.CharacterData?.characterName ?? c.FileName).ToList();
        }

        /// <summary>
        /// Loads character files from a specific directory.
        /// </summary>
        private static void LoadCharactersFromDirectory(string directory, Dictionary<string, CharacterFileInfo> characterFiles, bool isPlayerCreated)
        {
            try
            {
                string[] jsonFiles = Directory.GetFiles(directory, "*.json", SearchOption.TopDirectoryOnly);

                foreach (string filePath in jsonFiles)
                {
                    string fileName = Path.GetFileName(filePath);

                    // Skip if we already have a player-created version of this file
                    if (characterFiles.ContainsKey(fileName) && characterFiles[fileName].IsPlayerCreated)
                    {
                        continue;
                    }

                    // Try to load the character data (use absolute path directly)
                    DnD5eCharacterData characterData = null;
                    try
                    {
                        if (File.Exists(filePath))
                        {
                            string jsonContent = File.ReadAllText(filePath);
                            characterData = PlayerDataJsonLoader.LoadFromJson(jsonContent);
                        }
                    }
                    catch (System.Exception ex)
                    {
                        Debug.LogWarning($"CharacterFileService: Error loading {filePath}: {ex.Message}");
                    }

                    if (characterData != null)
                    {
                        characterFiles[fileName] = new CharacterFileInfo
                        {
                            FileName = fileName,
                            FullPath = filePath,
                            IsPlayerCreated = isPlayerCreated,
                            CharacterData = characterData
                        };
                    }
                    else
                    {
                        Debug.LogWarning($"CharacterFileService: Failed to load character from {filePath}");
                    }
                }
            }
            catch (System.Exception ex)
            {
                Debug.LogError($"CharacterFileService: Error loading characters from {directory}: {ex.Message}");
            }
        }

        /// <summary>
        /// Gets a character file by its filename.
        /// </summary>
        /// <param name="fileName">The filename (e.g., "MyCharacter.json")</param>
        /// <returns>Character file info if found, null otherwise</returns>
        public static CharacterFileInfo GetCharacterFile(string fileName)
        {
            var allFiles = GetAllCharacterFiles();
            return allFiles.FirstOrDefault(f => f.FileName == fileName);
        }

        /// <summary>
        /// Gets the display name for a character (for UI purposes).
        /// Returns the character's name, or the filename if unavailable.
        /// </summary>
        public static string GetCharacterDisplayName(CharacterFileInfo fileInfo)
        {
            if (fileInfo?.CharacterData == null)
            {
                return Path.GetFileNameWithoutExtension(fileInfo?.FileName ?? "Unknown");
            }

            if (!string.IsNullOrEmpty(fileInfo.CharacterData.characterName))
            {
                return fileInfo.CharacterData.characterName;
            }

            return Path.GetFileNameWithoutExtension(fileInfo.FileName);
        }

        /// <summary>
        /// Gets a short description for a character card (for UI purposes).
        /// Shows: "Level X Class - Race"
        /// </summary>
        public static string GetCharacterCardSubtitle(CharacterFileInfo fileInfo)
        {
            if (fileInfo?.CharacterData == null)
            {
                return "Click to select";
            }

            var data = fileInfo.CharacterData;
            string subtitle = "";

            if (data.level > 0)
            {
                subtitle = $"Level {data.level}";
            }

            if (!string.IsNullOrEmpty(data.characterClass))
            {
                if (!string.IsNullOrEmpty(subtitle))
                    subtitle += " ";
                subtitle += data.characterClass;
            }

            if (!string.IsNullOrEmpty(data.race))
            {
                if (!string.IsNullOrEmpty(subtitle))
                    subtitle += " - ";
                subtitle += data.RaceDisplayName;
            }

            return string.IsNullOrEmpty(subtitle) ? "Click to select" : subtitle;
        }
    }
}

