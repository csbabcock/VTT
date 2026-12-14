using System;
using System.IO;
using GameCore.PlayerData;
using NUnit.Framework;
using UnityEngine;

namespace GameCore.Tests.EditMode
{
    public class CharacterFileCreationTests
    {
        private string directory;

        [SetUp]
        public void SetUp()
        {
            directory = Path.Combine(Path.GetTempPath(), "VttCharacterCreation-" + Guid.NewGuid().ToString("N"));
            Directory.CreateDirectory(directory);
        }

        [TearDown]
        public void TearDown()
        {
            if (Directory.Exists(directory)) Directory.Delete(directory, true);
        }

        [Test]
        public void Create_ReloadsSavedSnapshotWithProficiencies()
        {
            var data = ValidCharacter();
            data.SetProficientSkills(new System.Collections.Generic.List<DnD5eSkill> { DnD5eSkill.Arcana });
            Assert.IsTrue(CharacterFileService.TryCreatePlayerCharacter(data, directory, out var file, out var error), error);
            data.characterName = "Changed after saving";

            var loaded = PlayerDataJsonLoader.LoadFromFile(file.FullPath);
            Assert.AreEqual("Test Wizard", loaded.characterName);
            Assert.AreEqual(16, loaded.intelligence);
            Assert.AreEqual(7, loaded.maxHitPoints);
            Assert.Contains(DnD5eSkill.Arcana, loaded.GetProficientSkills());
            Assert.AreEqual("Test Wizard", file.CharacterData.characterName);
            Assert.IsTrue(file.IsPlayerCreated);
            Assert.AreEqual(1, Directory.GetFiles(directory).Length);
        }

        [Test]
        public void DuplicateNames_CreateDistinctFilesAndPreserveExistingBytes()
        {
            string existing = Path.Combine(directory, "Test Wizard.json");
            File.WriteAllText(existing, "existing data");
            Assert.IsTrue(CharacterFileService.TryCreatePlayerCharacter(ValidCharacter(), directory, out var first, out var error), error);
            string firstJson = File.ReadAllText(first.FullPath);
            Assert.IsTrue(CharacterFileService.TryCreatePlayerCharacter(ValidCharacter(), directory, out var second, out error), error);

            Assert.AreNotEqual(first.FileName, second.FileName);
            Assert.AreEqual(firstJson, File.ReadAllText(first.FullPath));
            Assert.AreEqual("existing data", File.ReadAllText(existing));
            Assert.AreEqual(3, Directory.GetFiles(directory, "*.json").Length);
        }

        [TestCase(null)]
        [TestCase("")]
        [TestCase("   ")]
        public void InvalidName_DoesNotWriteOrChangeExistingData(string name)
        {
            string existing = Path.Combine(directory, "existing.json");
            File.WriteAllText(existing, "preserve");
            var data = ValidCharacter();
            data.characterName = name;
            Assert.IsFalse(CharacterFileService.TryCreatePlayerCharacter(data, directory, out var file, out var error));
            Assert.IsNull(file);
            Assert.IsNotEmpty(error);
            Assert.AreEqual("preserve", File.ReadAllText(existing));
            Assert.AreEqual(1, Directory.GetFiles(directory).Length);
        }

        [Test]
        public void InvalidData_DoesNotCreateDirectory()
        {
            string missing = Path.Combine(directory, "not-created");
            Assert.IsFalse(CharacterFileService.TryCreatePlayerCharacter(null, missing, out _, out _));
            var data = ValidCharacter();
            data.level = 0;
            Assert.IsFalse(CharacterFileService.TryCreatePlayerCharacter(data, missing, out _, out _));
            data.level = 21;
            Assert.IsFalse(CharacterFileService.TryCreatePlayerCharacter(data, missing, out _, out _));
            data.level = 1;
            data.race = "";
            Assert.IsFalse(CharacterFileService.TryCreatePlayerCharacter(data, missing, out _, out _));
            Assert.IsFalse(Directory.Exists(missing));
        }

        [Test]
        public void WriteFailure_ReturnsErrorAndPreservesExistingData()
        {
            string blockedDirectory = Path.Combine(directory, "blocked");
            File.WriteAllText(blockedDirectory, "preserve");
            Assert.IsFalse(CharacterFileService.TryCreatePlayerCharacter(ValidCharacter(), blockedDirectory, out var file, out var error));
            Assert.IsNull(file);
            Assert.IsNotEmpty(error);
            Assert.AreEqual("preserve", File.ReadAllText(blockedDirectory));
            Assert.AreEqual(1, Directory.GetFiles(directory).Length);
        }

        [Test]
        public void BundledTemplateDirectory_IsRejectedBeforeWriting()
        {
            Assert.IsFalse(CharacterFileService.TryCreatePlayerCharacter(ValidCharacter(),
                PlayerDataFilePaths.GetTemplateCharactersDirectory(), out var file, out var error));
            Assert.IsNull(file);
            StringAssert.Contains("read-only", error);
        }

        [Test]
        public void NameWithPathCharacters_IsOnlyDisplayData()
        {
            var data = ValidCharacter();
            data.characterName = "../outside\\name: *?";
            Assert.IsTrue(CharacterFileService.TryCreatePlayerCharacter(data, directory, out var file, out var error), error);
            Assert.AreEqual(directory, Path.GetDirectoryName(file.FullPath));
            Assert.AreEqual(data.characterName, PlayerDataJsonLoader.LoadFromFile(file.FullPath).characterName);
        }

        private static DnD5eCharacterData ValidCharacter()
        {
            return new DnD5eCharacterData
            {
                characterName = "Test Wizard", characterClass = "Wizard", race = "Human",
                level = 1, intelligence = 16, maxHitPoints = 7, currentHitPoints = 7
            };
        }
    }
}
