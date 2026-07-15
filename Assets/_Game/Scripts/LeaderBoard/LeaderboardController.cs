using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace OverMobile.Leaderboard
{
    public sealed class LeaderboardController : MonoBehaviour
    {
        [Header("UI")]
        [SerializeField] private ScrollRect _scrollRect;
        [SerializeField] private RectTransform _content;
        [SerializeField] private RectTransform _stickyLayer;

        [Header("Prefabs")]
        [SerializeField] private LeaderboardItemView _itemPrefab;
        [SerializeField]
        private PlayerLeaderboardSlotView _playerSlotPrefab;

        [Header("Sticky behavior")]
        [SerializeField]
        private StickyLeaderboardItem _stickyLeaderboardItem;

        [Header("Generation settings")]
        [SerializeField, Min(1)] private int _playersCount = 50;
        [SerializeField, Min(0)] private int _minScore = 100;
        [SerializeField, Min(1)] private int _maxScore = 100000;

        [Header("Random")]
        [SerializeField] private bool _useFixedSeed;
        [SerializeField] private int _fixedSeed = 12345;

        private readonly List<GameObject> _spawnedObjects = new List<GameObject>();

        private LeaderboardDataGenerator _dataGenerator;
        private PlayerLeaderboardSlotView _playerSlotView;

        private void Start() 
            => BuildLeaderboard();

        [ContextMenu("Rebuild Leaderboard")]
        public void BuildLeaderboard()
        {
            if (!IsConfigurationValid())
                return;

            ClearLeaderboard();

            int seed = _useFixedSeed
                ? _fixedSeed
                : Environment.TickCount;

            _dataGenerator = new LeaderboardDataGenerator(seed);

            IReadOnlyList<LeaderboardEntryData> entries;

            try
            {
                entries = _dataGenerator.Generate(_playersCount, _minScore, _maxScore);
            }
            catch (Exception exception)
            {
                Debug.LogException(exception, this);
                return;
            }

            foreach (LeaderboardEntryData entry in entries)
            {
                CreateEntry(entry);
            }

            InitializeStickyItem();

            Canvas.ForceUpdateCanvases();
            LayoutRebuilder.ForceRebuildLayoutImmediate(_content);
            Canvas.ForceUpdateCanvases();

            _stickyLeaderboardItem.RefreshAfterLayoutChanged();

            ScrollToTop();
        }

        private void CreateEntry(LeaderboardEntryData entry)
        {
            if (entry.IsCurrentPlayer)
            {
                CreateCurrentPlayerEntry(entry);
                return;
            }

            LeaderboardItemView itemView = Instantiate(_itemPrefab, _content);

            itemView.Render(entry);

            _spawnedObjects.Add(itemView.gameObject);
        }

        private void CreateCurrentPlayerEntry(
            LeaderboardEntryData entry)
        {
            _playerSlotView = Instantiate(_playerSlotPrefab, _content);

            _playerSlotView.Render(entry);

            _spawnedObjects.Add(_playerSlotView.gameObject);
        }

        private void InitializeStickyItem()
        {
            if (_playerSlotView == null)
            {
                Debug.LogError("Current player slot was not created.", this);

                return;
            }

            _stickyLeaderboardItem.Initialize(_scrollRect, _playerSlotView.Slot, _playerSlotView.PlayerItem, _stickyLayer);
        }

        private void ScrollToTop()
        {
            _scrollRect.StopMovement();
            _scrollRect.verticalNormalizedPosition = 1f;
        }

        private void ClearLeaderboard()
        {
            _stickyLeaderboardItem.ResetState();

            for (int index = _spawnedObjects.Count - 1; index >= 0; index--)
            {
                GameObject spawnedObject = _spawnedObjects[index];

                if (spawnedObject != null)
                    Destroy(spawnedObject);
            }

            _spawnedObjects.Clear();
            _playerSlotView = null;
        }

        private bool IsConfigurationValid()
        {
            bool isValid = true;

            if (_scrollRect == null)
            {
                Debug.LogError("ScrollRect is not assigned.", this);

                isValid = false;
            }

            if (_content == null)
            {
                Debug.LogError("Content is not assigned.", this);

                isValid = false;
            }

            if (_stickyLayer == null)
            {
                Debug.LogError("StickyLayer is not assigned.", this);

                isValid = false;
            }

            if (_itemPrefab == null)
            {
                Debug.LogError("Leaderboard item prefab is not assigned.", this);

                isValid = false;
            }

            if (_playerSlotPrefab == null)
            {
                Debug.LogError( "Player slot prefab is not assigned.", this);

                isValid = false;
            }

            if (_stickyLeaderboardItem == null)
            {
                Debug.LogError("StickyLeaderboardItem is not assigned.", this);

                isValid = false;
            }

            if (_minScore > _maxScore)
            {
                Debug.LogError("Minimum score cannot exceed maximum score.", this);

                isValid = false;
            }

            return isValid;
        }
    }
}