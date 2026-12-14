using System.IO;

namespace GameCore.PlayerData.Rulesets
{
    /// <summary>Catalog locations for Editor authoring and desktop player builds.</summary>
    public static class RulesetContentPaths
    {
        public static string GetDirectory(string rulesetId, bool isEditor,
            string dataPath, string streamingAssetsPath)
        {
            return Path.Combine(isEditor ? dataPath : streamingAssetsPath,
                "GameData", "Rulesets", rulesetId);
        }
    }
}
