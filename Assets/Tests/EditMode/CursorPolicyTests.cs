using GameCore.EncounterMode.Services;
using NUnit.Framework;
using UnityEngine;

namespace GameCore.Tests.EditMode
{
    public sealed class CursorPolicyTests
    {
        [TestCase(false, false, false, CursorLockMode.Locked)]
        [TestCase(false, true, false, CursorLockMode.Confined)]
        [TestCase(false, false, true, CursorLockMode.Confined)]
        [TestCase(false, true, true, CursorLockMode.Confined)]
        [TestCase(true, false, true, CursorLockMode.None)]
        [TestCase(true, true, false, CursorLockMode.None)]
        public void RestoreModeOnFocus(bool dm, bool sheet, bool encounter, CursorLockMode expected)
        {
            Assert.AreEqual(expected, CursorPolicyLocator.Resolve(dm, sheet, encounter));
        }
    }
}
