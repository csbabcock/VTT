using System;

namespace GameCore.DmTools
{
    /// <summary>
    /// Netcode-agnostic DM spectate seam. The networking layer registers concrete
    /// camera wiring so UI and core DM tools avoid a GameCore.Networking reference.
    /// </summary>
    public static class DmPlayerSpectateGateway
    {
        private static Action _ensureRuntime;
        private static Func<ulong, bool> _canSpectateActor;
        private static Action _exitSpectate;

        public static void Register(Action ensureRuntime, Func<ulong, bool> canSpectateActor, Action exitSpectate)
        {
            _ensureRuntime = ensureRuntime;
            _canSpectateActor = canSpectateActor;
            _exitSpectate = exitSpectate;
        }

        public static void EnsureForLocalSession() => _ensureRuntime?.Invoke();

        public static bool CanSpectateActor(ulong actorId) =>
            _canSpectateActor != null && _canSpectateActor(actorId);

        public static void ExitSpectate() => _exitSpectate?.Invoke();
    }
}
