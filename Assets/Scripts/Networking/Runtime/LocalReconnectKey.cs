using System;
using System.IO;
using GameCore.PlayerData;
using UnityEngine;

namespace GameCore.Networking
{
    // Keep a per-session identifier outside the portable character JSON.
    internal static class LocalReconnectKey
    {
        internal static string ForCurrentSave(string sessionId)
        {
            string key = Guid.NewGuid().ToString("N");
            if (!Guid.TryParseExact(sessionId, "N", out _) ||
                PlayerDataServiceLocator.Service is not JsonPlayerDataService json ||
                string.IsNullOrEmpty(json.CharacterFileName))
                return key;

            try
            {
                string directory = Path.Combine(Application.persistentDataPath, "Reconnect");
                Directory.CreateDirectory(directory);
                string path = Path.Combine(directory, json.CharacterFileName + ".seat");
                if (File.Exists(path))
                {
                    string[] lines = File.ReadAllLines(path);
                    if (lines.Length == 2 && lines[0] == sessionId && Guid.TryParseExact(lines[1], "N", out _))
                        return lines[1];
                }
                File.WriteAllLines(path, new[] { sessionId, key });
            }
            catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException)
            {
                Debug.LogWarning("Unable to cache the reconnect key. Ask the DM to verify combat state on rejoin.");
            }
            return key;
        }
    }
}
