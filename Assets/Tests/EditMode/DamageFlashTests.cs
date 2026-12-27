using NUnit.Framework;
using UnityEditor;
using UnityEngine;

namespace GameCore.Tests.EditMode
{
    public sealed class DamageFlashTests
    {
        [Test]
        public void DamageFlash_ShaderIsIncludedInStandalonePlayers()
        {
            // EntityCombatOverlay finds this shader by name. Scene dependency scanning misses it.
            var shader = Shader.Find("GameCore/Combat/Silhouette");
            Assert.IsNotNull(shader);
            using var settings = new SerializedObject(
                AssetDatabase.LoadAllAssetsAtPath("ProjectSettings/GraphicsSettings.asset")[0]);
            var included = settings.FindProperty("m_AlwaysIncludedShaders");
            for (int i = 0; i < included.arraySize; i++)
                if (included.GetArrayElementAtIndex(i).objectReferenceValue == shader)
                    return;

            Assert.Fail("Standalone damage feedback requires the combat silhouette shader.");
        }
    }
}
