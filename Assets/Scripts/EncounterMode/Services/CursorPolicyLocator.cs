using UnityEngine;

namespace GameCore.EncounterMode.Services
{
    /// <summary>Use the same HUD policy on state changes and when a player window regains focus.</summary>
    public interface ICursorPolicy
    {
        CursorLockMode CursorMode { get; }
    }

    public static class CursorPolicyLocator
    {
        public static ICursorPolicy Policy { get; set; }

        public static CursorLockMode Resolve(bool dm, bool sheetOpen, bool encounter) =>
            dm ? CursorLockMode.None :
            sheetOpen || encounter ? CursorLockMode.Confined : CursorLockMode.Locked;

        public static void Apply(CursorLockMode mode)
        {
            if (!Application.isFocused) return;
            Cursor.lockState = mode;
            Cursor.visible = mode != CursorLockMode.Locked;
        }

        public static void Clear() => Policy = null;
    }
}
