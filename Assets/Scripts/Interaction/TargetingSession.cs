using System;
using GameCore.Visuals.Highlight;
using UnityEngine;

namespace GameCore.Interaction
{
    // One cursor owner. The action supplies its candidate policy and receives a typed selection.
    public sealed class TargetingSession
    {
        private readonly HoverHighlightService _hover;
        private Func<Camera, Vector2, bool, bool> _pick;
        public int Revision { get; private set; }
        public bool IsActive => _pick != null;
        public event Action Cancelled;

        public TargetingSession(IEntityHighlightPresenter presenter = null) =>
            _hover = new HoverHighlightService(presenter ?? new QuickOutlineHighlightPresenter());

        public void Begin<T>(Func<Camera, Vector2, T> resolve, Func<T, Transform> root, Action<T> selected)
            where T : class
        {
            Cancel();
            _pick = (camera, point, confirm) =>
            {
                T candidate = resolve(camera, point);
                var transform = candidate == null ? null : root(candidate);
                if (!confirm || transform == null)
                {
                    _hover.UpdateHover(transform);
                    return false;
                }

                // Consume the click before dispatch. A callback can immediately begin a new selection.
                _pick = null;
                ClearHover();
                selected(candidate);
                return true;
            };
        }

        public void Hover(Camera camera, Vector2 point) => _pick?.Invoke(camera, point, false);
        public bool Confirm(Camera camera, Vector2 point) => _pick?.Invoke(camera, point, true) == true;
        public void ClearHover() => _hover.Clear();
        public void Cancel()
        {
            Revision++;
            _pick = null;
            ClearHover();
            Cancelled?.Invoke();
        }
    }
}
