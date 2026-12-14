using GameCore.Actors;
using GameCore.DmTools;
using UnityEngine;

namespace GameCore.Networking
{
    /// <summary>
    /// Mirrors a selected player's replicated camera onto the DM's main camera.
    /// Local-only; not networked.
    /// </summary>
    [DisallowMultipleComponent]
    [RequireComponent(typeof(Camera))]
    [DefaultExecutionOrder(200)]
    public class DmPlayerSpectateController : MonoBehaviour
    {
        [SerializeField] private float _positionSharpness = 25f;
        [SerializeField] private float _rotationSharpness = 30f;

        private Camera _camera;
        private DmFlyCameraController _flyCamera;
        private readonly PlayerViewStateSmoother _viewStateSmoother = new PlayerViewStateSmoother();
        private bool _isSpectating;
        private ulong _spectatedActorId = 0;
        private Vector3 _savedFlyPosition;
        private Quaternion _savedFlyRotation;
        private bool _savedOrthographic;
        private float _savedFieldOfView;

        private void Awake()
        {
            _camera = GetComponent<Camera>();
            _flyCamera = GetComponent<DmFlyCameraController>();
        }

        private void LateUpdate()
        {
            if (!SessionRoleLocator.IsDungeonMaster)
            {
                if (_isSpectating)
                    ExitSpectate();
                return;
            }

            if (!DmPlayerSpectateLocator.IsSpectating)
            {
                if (_isSpectating)
                    ExitSpectate();
                return;
            }

            if (!_isSpectating)
                EnterSpectate();

            ulong actorId = DmPlayerSpectateLocator.SpectatedActorId;
            if (actorId != _spectatedActorId)
            {
                _spectatedActorId = actorId;
                _viewStateSmoother.Reset();
            }

            NetworkPlayerViewState viewState = ResolveViewState(actorId);
            if (viewState == null)
                return;

            PlayerViewStateNetwork target = viewState.ViewState;
            PlayerViewStateNetwork smoothed = _viewStateSmoother.Step(
                target,
                Time.deltaTime,
                _positionSharpness,
                _rotationSharpness);
            smoothed.ApplyTo(_camera);
        }

        public void ExitSpectate()
        {
            if (!_isSpectating)
            {
                DmPlayerSpectateLocator.Clear();
                return;
            }

            _isSpectating = false;
            _spectatedActorId = 0;
            DmPlayerSpectateLocator.Clear();

            if (_flyCamera != null)
                _flyCamera.enabled = true;

            if (_camera != null)
            {
                _camera.transform.SetPositionAndRotation(_savedFlyPosition, _savedFlyRotation);
                _camera.orthographic = _savedOrthographic;
                if (!_savedOrthographic)
                    _camera.fieldOfView = _savedFieldOfView;
            }
        }

        private void EnterSpectate()
        {
            _isSpectating = true;
            _spectatedActorId = DmPlayerSpectateLocator.SpectatedActorId;
            _viewStateSmoother.Reset();

            if (_camera != null)
            {
                _savedFlyPosition = _camera.transform.position;
                _savedFlyRotation = _camera.transform.rotation;
                _savedOrthographic = _camera.orthographic;
                _savedFieldOfView = _camera.fieldOfView;
            }

            if (_flyCamera != null)
                _flyCamera.enabled = false;
        }

        private static NetworkPlayerViewState ResolveViewState(ulong actorId)
        {
            if (actorId == 0)
                return null;

            IActor actor = ActorRegistry.GetById(actorId);
            if (actor?.Transform == null)
                return null;

            return actor.Transform.GetComponent<NetworkPlayerViewState>();
        }
    }
}
