using System.IO;
using UnityEditor.Build;
using UnityEngine;

namespace GameCore.Editor
{
    /// <summary>Packages authored rules catalogs without moving or duplicating source assets.</summary>
    public sealed class RulesetContentBuildProcessor : BuildPlayerProcessor
    {
        public override int callbackOrder => 0;

        public override void PrepareForBuild(BuildPlayerContext buildPlayerContext)
        {
            string source = Path.Combine(Application.dataPath, "GameData", "Rulesets");
            if (!Directory.Exists(source))
                throw new BuildFailedException($"Ruleset content directory is missing: {source}");

            string[] files = Directory.GetFiles(source, "*.json", SearchOption.AllDirectories);
            string[] backgroundFiles = Directory.GetFiles(Path.Combine(source, "DnD5e", "backgrounds"), "*.txt", SearchOption.TopDirectoryOnly);
            if (files.Length == 0)
                throw new BuildFailedException($"No ruleset JSON catalogs found in {source}");

            foreach (string file in files)
            {
                string destination = Path.Combine("GameData", "Rulesets",
                    Path.GetRelativePath(source, file)).Replace('\\', '/');
                buildPlayerContext.AddAdditionalPathToStreamingAssets(file, destination);
            }
            foreach (string file in backgroundFiles)
            {
                string destination = Path.Combine("GameData", "Rulesets", "DnD5e", "backgrounds",
                    Path.GetFileName(file)).Replace('\\', '/');
                buildPlayerContext.AddAdditionalPathToStreamingAssets(file, destination);
            }
        }
    }
}
