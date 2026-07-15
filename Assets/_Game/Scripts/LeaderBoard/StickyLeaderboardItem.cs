using UnityEngine;
using UnityEngine.UI;

namespace OverMobile.Leaderboard
{
    public sealed class StickyLeaderboardItem : MonoBehaviour
    {
        private enum StickyState
        {
            Normal,
            Top,
            Bottom
        }

        private static readonly Vector2 CenterAnchor = new(0.5f, 0.5f);
        private static readonly Vector2 StretchMin = Vector2.zero;
        private static readonly Vector2 StretchMax = Vector2.one;

        [Header("References")]
        [SerializeField] private ScrollRect _scrollRect;
        [SerializeField] private RectTransform _playerSlot;
        [SerializeField] private RectTransform _playerItem;
        [SerializeField] private RectTransform _stickyLayer;

        [Header("Sticky position")]
        [SerializeField, Min(0f)] private float _topOffset;
        [SerializeField, Min(0f)] private float _bottomOffset;
        [SerializeField, Min(0f)] private float _stickThreshold = 0.5f;

        [Header("Optimization")]
        [SerializeField, Min(0f)] private float _positionChangeThreshold = 1f;

        private RectTransform _viewport;

        private StickyState _state = StickyState.Normal;

        private float _lastSlotBottom = float.NaN;
        private float _lastSlotTop = float.NaN;
        private bool _isSubscribed;

        private readonly Vector3[] _slotCorners = new Vector3[4];

        private void Awake()
            => CacheReferences();

        private void OnEnable() 
            => Subscribe();

        private void Start()
        {
            ResetState();
            RefreshAfterLayoutChanged();
        }

        private void OnDisable() 
            => Unsubscribe();

        public void Initialize(ScrollRect scrollRect, RectTransform playerSlot, RectTransform playerItem, RectTransform stickyLayer)
        {
            Unsubscribe();

            _scrollRect = scrollRect;
            _playerSlot = playerSlot;
            _playerItem = playerItem;
            _stickyLayer = stickyLayer;
            _viewport = _scrollRect != null
                ? _scrollRect.viewport
                : null;

            ResetState();
            Subscribe();
        }

        private void OnScrollChanged(Vector2 normalizedPosition)
            => RefreshPosition();

        public void RefreshPosition()
        {
            if (IsValid() == false)
                return;

            GetSlotBoundsInViewport(out float slotBottom, out float slotTop);

            if (!HasPositionChanged(slotBottom, slotTop))
                return;

            SaveSlotPosition(slotBottom, slotTop);

            StickyState desiredState = CalculateDesiredState(slotBottom, slotTop, _viewport.rect.yMin, _viewport.rect.yMax);

            ApplyState(desiredState);
        }

        public void RefreshAfterLayoutChanged()
        {
            if (IsValid() == false)
                return;

            Canvas.ForceUpdateCanvases();

            if (_scrollRect.content != null)
                LayoutRebuilder.ForceRebuildLayoutImmediate(_scrollRect.content);

            Canvas.ForceUpdateCanvases();

            ResetPositionCache();
            RefreshPosition();
        }

        public void ResetState()
        {
            CacheReferences();

            if (_playerItem == null || _playerSlot == null)
                return;

            ChangeParentIfNeeded(_playerSlot);
            PrepareForNormal();

            _state = StickyState.Normal;

            ResetPositionCache();
        }

        private void Subscribe()
        {
            if (_isSubscribed || _scrollRect == null)
                return;

            _scrollRect.onValueChanged.AddListener(OnScrollChanged);
            _isSubscribed = true;
        }

        private void Unsubscribe()
        {
            if (!_isSubscribed || _scrollRect == null)
                return;

            _scrollRect.onValueChanged.RemoveListener(OnScrollChanged);
            _isSubscribed = false;
        }

        private void ApplyState(StickyState desiredState)
        {
            switch (desiredState)
            {
                case StickyState.Top:
                    ApplyStickyState(
                        StickyState.Top,
                        _viewport.rect.yMax,
                        isTop: true,
                        _topOffset);
                    break;

                case StickyState.Bottom:
                    ApplyStickyState(
                        StickyState.Bottom,
                        _viewport.rect.yMin,
                        isTop: false,
                        _bottomOffset);
                    break;

                case StickyState.Normal:
                    ApplyNormalState();
                    break;
            }
        }

        private void ApplyStickyState(StickyState desiredState, float viewportEdge, bool isTop, float offset)
        {
            bool hierarchyIsCorrect = _playerItem.parent == _stickyLayer;

            if (_state != desiredState || hierarchyIsCorrect == false)
                MoveToStickyLayerIfNeeded();

            SetStickyPosition(viewportEdge, isTop, offset);

            _state = desiredState;
        }

        private void ApplyNormalState()
        {
            bool hierarchyIsCorrect =
                _playerItem.parent == _playerSlot;

            if (_state != StickyState.Normal || hierarchyIsCorrect == false)
                ReturnToSlotIfNeeded();
            else if (HasNormalRectTransformSettings() == false)
                PrepareForNormal();

            _state = StickyState.Normal;
        }

        private void MoveToStickyLayerIfNeeded()
        {
            if (_playerItem.parent == _stickyLayer)
                return;

            Vector2 slotSize = _playerSlot.rect.size;

            ChangeParentIfNeeded(_stickyLayer);
            PrepareForSticky();

            _playerItem.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, slotSize.x);

            _playerItem.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, slotSize.y);

            _stickyLayer.SetAsLastSibling();
        }

        private void ReturnToSlotIfNeeded()
        {
            ChangeParentIfNeeded(_playerSlot);
            PrepareForNormal();
        }

        private void ChangeParentIfNeeded(RectTransform newParent)
        {
            if (_playerItem.parent == newParent)
                return;

            _playerItem.SetParent(newParent, false);
        }

        private StickyState CalculateDesiredState(float slotBottom, float slotTop, float viewportBottom, float viewportTop)
        {
            if (slotTop >= viewportTop - _stickThreshold)
                return StickyState.Top;

            if (slotBottom <= viewportBottom + _stickThreshold)
                return StickyState.Bottom;

            return StickyState.Normal;
        }

        private void PrepareForSticky()
        {
            _playerItem.anchorMin = CenterAnchor;
            _playerItem.anchorMax = CenterAnchor;
            _playerItem.pivot = CenterAnchor;
        }

        private void PrepareForNormal()
        {
            _playerItem.anchorMin = StretchMin;
            _playerItem.anchorMax = StretchMax;
            _playerItem.pivot = CenterAnchor;

            _playerItem.offsetMin = Vector2.zero;
            _playerItem.offsetMax = Vector2.zero;
        }

        private bool HasNormalRectTransformSettings()
        {
            return _playerItem.anchorMin == StretchMin
                && _playerItem.anchorMax == StretchMax
                && _playerItem.pivot == CenterAnchor
                && _playerItem.offsetMin == Vector2.zero
                && _playerItem.offsetMax == Vector2.zero;
        }

        private void SetStickyPosition(float viewportEdge, bool isTop, float offset)
        {
            float halfHeight = _playerItem.rect.height * 0.5f;

            float centerY = isTop
                ? viewportEdge - halfHeight - offset
                : viewportEdge + halfHeight + offset;

            Vector3 worldPosition = _viewport.TransformPoint(new Vector3(0f, centerY, 0f));

            Vector3 localPosition = _stickyLayer.InverseTransformPoint(worldPosition);

            _playerItem.anchoredPosition = new Vector2(0f, localPosition.y);
        }

        private void GetSlotBoundsInViewport(out float bottom, out float top)
        {
            _playerSlot.GetWorldCorners(_slotCorners);

            Vector3 bottomLeft = _viewport.InverseTransformPoint(_slotCorners[0]);

            Vector3 topLeft = _viewport.InverseTransformPoint(_slotCorners[1]);

            bottom = bottomLeft.y;
            top = topLeft.y;
        }

        private bool HasPositionChanged(float slotBottom, float slotTop)
        {
            if (float.IsNaN(_lastSlotBottom) || float.IsNaN(_lastSlotTop))
                return true;

            return Mathf.Abs(slotBottom - _lastSlotBottom) >= _positionChangeThreshold
                || Mathf.Abs(slotTop - _lastSlotTop) >= _positionChangeThreshold;
        }

        private void SaveSlotPosition(float slotBottom, float slotTop)
        {
            _lastSlotBottom = slotBottom;
            _lastSlotTop = slotTop;
        }

        private void ResetPositionCache()
        {
            _lastSlotBottom = float.NaN;
            _lastSlotTop = float.NaN;
        }

        private void CacheReferences()
        {
            if (_scrollRect != null)
                _viewport = _scrollRect.viewport;
        }

        private bool IsValid()
        {
            return _scrollRect != null
                && _viewport != null
                && _playerSlot != null
                && _playerItem != null
                && _stickyLayer != null;
        }
    }
}
